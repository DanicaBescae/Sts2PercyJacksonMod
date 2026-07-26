using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Cards.Rare;

public class HoldingTheSky : PercyJacksonCard
{
    public HoldingTheSky() : base(1, CardType.Skill,
        CardRarity.Rare, TargetType.Self)
    {
        WithBlock(6, 1);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var blockAmount = PileType.Hand.GetPile(Owner).Cards.Count;
        for (var i = 0; i < blockAmount; i++) await CommonActions.CardBlock(this, play);
        await PowerCmd.Apply<NextTurnNoDrawPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }
}