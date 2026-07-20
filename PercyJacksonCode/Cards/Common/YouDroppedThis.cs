using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PercyJackson.PercyJacksonCode.Cards;

namespace PercyJackson.PercyJacksonCode.Cards.Common;

public class YouDroppedThis : PercyJacksonCard
{
    public YouDroppedThis() : base(1, CardType.Skill,
        CardRarity.Common, TargetType.Self)
    {
        WithBlock(8,3);
        WithCards(1);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, DynamicVars.Cards.IntValue);
        var discardedCards =
            (await CardSelectCmd.FromCombatPile(choiceContext, PileType.Discard.GetPile(Owner), Owner, prefs)).ToList();
        if (discardedCards.Count == 0)
            return;
        await CardPileCmd.Add(discardedCards, PileType.Draw, CardPilePosition.Top);
    }
}