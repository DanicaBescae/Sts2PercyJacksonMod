using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using PercyJackson.PercyJacksonCode.Extensions;
using PercyJackson.PercyJacksonCode.Hooks;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Models;

public class TideManager(): CustomSingletonModel(HookType.Combat)
{
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side != CombatSide.Player) return;
        foreach (var player in participants.Where(c => c.IsPlayer))
        {
            if (player.Player == null) continue;
            if (player.Player.PlayerCombatState.Tide().MaxTide > 0)
                await UpdateTide(player.Player, 1);
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player) return;
        var players = participants.Where(c => c.IsPlayer).ToList();
        await ApplyVigorFromTideToAll(choiceContext, players);
        foreach (var player in players)
        {
            if (player.Player == null) continue;
            await ClearTempMaxTide(player.Player);
            player.Player.PlayerCombatState.Tide().TideGainedThisTurn = 0;
        }
    }

    private static async Task ApplyVigorFromTideToAll(PlayerChoiceContext choiceContext, List<Creature> players)
    {
        foreach (var creature in players)
        {
            if (creature.Player == null) continue;
            var player = creature.Player;
            if (player.PlayerCombatState.Tide().CurrentTide == 0) continue;
            var tide = player.PlayerCombatState.Tide().CurrentTide;
            var maxTide = player.PlayerCombatState.Tide().MaxTide;
            await PowerCmd.Apply<VigorPower>(choiceContext, player.Creature, Math.Min(tide, maxTide), player.Creature,
                null);
        }
    }

    public static async Task Unleash(PlayerChoiceContext choiceContext, ICombatState combatState, Player player, int amount)
    {
        var actualUnleashAmount = Math.Min(player.PlayerCombatState.Tide().CurrentTide, amount);
        await UpdateTide(player, amount, true);
        for (var i = 0; i < actualUnleashAmount; i++)
        {
            if (player.HasPower<DoubleWavePunchPower>())
            {
                await CreatureCmd.Damage(choiceContext, combatState.HittableEnemies.ToList(), actualUnleashAmount,
                    ValueProp.Move, player.Creature);
            }
            else
            {
                await CreatureCmd.Damage(choiceContext, combatState.HittableEnemies.ToList(), actualUnleashAmount,
                    ValueProp.Unpowered, player.Creature);
            }
        }
    }

    public static async Task UpdateTide(Player player, int tideChange, bool negative = false)
    {
        var shouldGainTide =
            PercyJacksonHooks.ShouldGainTide(player.Creature.CombatState, new ThrowingPlayerChoiceContext(), player);
        if (!negative && shouldGainTide) await RaiseTide(player, tideChange);
        else if (negative) await LowerTide(player, tideChange);
    }

    public static async Task UpdateMaxTide(Player player, int tideChange, bool temporary = false, bool negative = false)
    {
        var tide = player.PlayerCombatState.Tide();
        var actualTideChange = negative ? tideChange * -1 : tideChange;
        
        if (negative && tide.CurrentTide == tide.MaxTide) tide.CurrentTide -= tideChange;
        
        if (temporary) tide.TempMaxTide = tide.MaxTide + actualTideChange;
        else tide.MaxTide += actualTideChange;

        await PercyJacksonHooks.OnMaxTideChanged(player.Creature.CombatState, new ThrowingPlayerChoiceContext(), player);
    }

    private static Task ClearTempMaxTide(Player player)
    {
        player.PlayerCombatState.Tide().TempMaxTide = 0;
        return Task.CompletedTask;
    }

    private static async Task RaiseTide(Player player, int tideChange)
    {
        var tideCombatState = player.PlayerCombatState.Tide();
        tideCombatState.CurrentTide += tideChange;
        tideCombatState.TideGainedThisCombat += tideChange;
        tideCombatState.TideGainedThisTurn += tideChange;
        await Task.CompletedTask;
    }

    private static async Task LowerTide(Player player, int tideChange)
    {
        var tideCombatState = player.PlayerCombatState.Tide();
        tideCombatState.CurrentTide = Math.Max(0, tideCombatState.CurrentTide - tideChange);
        await Task.CompletedTask;
    }
}