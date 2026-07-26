using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace PercyJackson.PercyJacksonCode.Powers;

public class GuiltyPower: PercyJacksonPower
{
    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
    
    public override async Task BeforeSideTurnStart(PlayerChoiceContext choiceContext, CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (side == Owner.Side) return;
        
        var guiltyCards = new CardPileAddResult[Amount];
        for (var i = 0; i < Amount; i++)
        {
            var enemy = Owner.Player?.RunState.Rng.CombatTargets.NextItem(CombatState.HittableEnemies);
            if (enemy == null) return;
            var hpLoss = enemy.CurrentHp * 0.05M;
            await CreatureCmd.Damage(choiceContext, enemy, hpLoss, ValueProp.Unblockable | ValueProp.Unpowered, null,
                null);

            var guiltyCard = CombatState.CreateCard<Guilty>(Owner.Player);
            guiltyCard.AddKeyword(CardKeyword.Ethereal);
            guiltyCards[i] =
                await CardPileCmd.AddGeneratedCardToCombat(guiltyCard, PileType.Draw, Owner.Player,
                    CardPilePosition.Random);
        }

        CardCmd.PreviewCardPileAdd(guiltyCards);
        await Cmd.Wait(0.2f);
    }
}