using System.Security.AccessControl;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Commands;

namespace PercyJackson.PercyJacksonCode.Cards.Common;

public class PoolDay : PercyJacksonCard
{
    public PoolDay() : base(1, CardType.Skill,
        CardRarity.Common, TargetType.Self)
    {
        WithBlock(5);
        WithCards(1, 1);
        WithTip(FloatKeyword);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        var selectedCards = new CardModel[DynamicVars.Cards.IntValue];
        for (var i = 0; i < DynamicVars.Cards.IntValue; i++) {
            var pile = PileType.Draw.GetPile(Owner);
            var card = Owner.RunState.Rng.CombatCardSelection.NextItem(pile.Cards);
            if (card == null)
                return;
            await PjoCardCommand.Float(choiceContext, Owner, card, play);
            selectedCards[i] = card;
        } 
        if (selectedCards.Length > 0) CardCmd.Preview(selectedCards, 0.5f);
    }
}