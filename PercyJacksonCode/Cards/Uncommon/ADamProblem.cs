using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Cards.Token;
using PercyJackson.PercyJacksonCode.Models;

namespace PercyJackson.PercyJacksonCode.Cards.Uncommon;

public class ADamProblem : PercyJacksonCard
{
    public ADamProblem() : base(2, CardType.Skill,
        CardRarity.Uncommon, TargetType.Self)
    {
        WithCards(2, 1);
        WithCalculatedVar("HitCount", 0,
            (c, _) => Math.Min(CardPile.MaxCardsInHand,
                PileType.Hand.GetPile(c.Owner).Cards.Count + c.DynamicVars.Cards.IntValue));
        WithWater();
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        for (var i = 0; i < DynamicVars.Cards.IntValue; i++)
        {
            var water = CombatState.CreateCard<Water>(Owner);
            await CardPileCmd.Add(water, PileType.Hand);
        }

        await TideManager.Unleash(choiceContext, CombatState, Owner, PileType.Hand.GetPile(Owner).Cards.Count);
    }
}