using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using PercyJackson.PercyJacksonCode.Character;
using PercyJackson.PercyJacksonCode.Models;

namespace PercyJackson.PercyJacksonCode.Cards.Uncommon;

public class UnexpectedStrategy : PercyJacksonCard
{
    public UnexpectedStrategy() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
        WithTip(ComboKeyword);
        WithKeyword(CardKeyword.Exhaust);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var cards = CardFactory.GetForCombat(Owner,
            Owner.Character.CardPool.GetUnlockedCards(Owner.UnlockState, Owner.RunState.CardMultiplayerConstraint)
                .Where(c => !c.Keywords.Contains(ComboKeyword)), 1, Owner.RunState.Rng.CombatCardGeneration).ToList();

        foreach (var card in cards)
        {
            card.AddKeyword(ComboKeyword);
            card.EnergyCost.SetThisTurn(0);
        }
        
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }
}