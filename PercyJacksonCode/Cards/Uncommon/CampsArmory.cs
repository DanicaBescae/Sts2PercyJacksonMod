using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Models;

namespace PercyJackson.PercyJacksonCode.Cards.Uncommon;

public class CampsArmory : PercyJacksonCard
{
    public CampsArmory() : base(1, CardType.Attack,
        CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(7, 2);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        do
        {
            await CardPileCmd.Draw(choiceContext, Owner);
            var attacksInHand = CardPile.GetCards(Owner, PileType.Hand)
                .Where(c => c.Type == CardType.Attack && c != this);
            if (attacksInHand.Count() >= 2) break;
        }
        while (CardPile.GetCards(Owner, PileType.Hand).Count() < CardPile.MaxCardsInHand);
    }
}