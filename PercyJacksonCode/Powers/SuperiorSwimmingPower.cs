using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Commands;
using PercyJackson.PercyJacksonCode.Hooks;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Powers;

public class SuperiorSwimmingPower() : PercyJacksonPower, IOnMaxTideChanged
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(PercyJacksonCard.FloatKeyword),
        HoverTipFactory.FromKeyword(PercyJacksonCard.TideKeyword)
    ];

    public async Task OnMaxTideChanged(PlayerChoiceContext choiceContext, Player player, bool fromOverflow = false)
    {
        await ApplyFloat(choiceContext, player);
    }

    private async Task ApplyFloat(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.Creature != Owner) return;
        var topDraw = Owner.Player.RunState.Rng.CombatCardSelection.NextItem(PileType.Draw.GetPile(Owner.Player).Cards);
        if (topDraw == null) return;
        await PjoCardCommand.Float(choiceContext, player, topDraw, null);
    }
}