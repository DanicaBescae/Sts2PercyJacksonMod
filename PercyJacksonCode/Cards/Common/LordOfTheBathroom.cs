using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Cards.Token;
using PercyJackson.PercyJacksonCode.Models;

namespace PercyJackson.PercyJacksonCode.Cards.Common;

public class LordOfTheBathroom : PercyJacksonCard
{
    public LordOfTheBathroom() : base(0, CardType.Attack,
        CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(4, 2);
        WithCards(2);
        WithTip(typeof(Water));
        WithTip(UnleashKeyword);
        WithVar("Unleash", 2);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await TideManager.Unleash(choiceContext, CombatState, Owner, DynamicVars["Unleash"].IntValue);
        var cards = new List<CardModel>();
        for (var i = 0; i < DynamicVars["Cards"].IntValue; i++)
            cards.Add(CombatState.CreateCard<Water>(Owner));
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }
}