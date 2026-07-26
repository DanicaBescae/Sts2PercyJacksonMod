using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace PercyJackson.PercyJacksonCode.Cards.Uncommon;

public class LifeBuoy: PercyJacksonCard
{
    public LifeBuoy() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithBlock(8, 3);
        WithKeyword(FloatKeyword);
    }

    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card.Owner != Owner || Pile.Type != PileType.Hand) return Task.CompletedTask;
        var cardsInHand = PileType.Hand.GetPile(Owner).Cards;
        var thisCardPosition = cardsInHand.IndexOf(this);
        if (thisCardPosition < 0) return Task.CompletedTask;
        for (var i = Math.Max(thisCardPosition - 1, 0); i < thisCardPosition + 2; i++)
        {
            if (i >= cardsInHand.Count) break;
            if (!cardsInHand[i].Keywords.Contains(FloatKeyword)) cardsInHand[i].AddKeyword(FloatKeyword);
        }
        return Task.CompletedTask;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardBlock(this, DynamicVars.Block, cardPlay);
    }
}