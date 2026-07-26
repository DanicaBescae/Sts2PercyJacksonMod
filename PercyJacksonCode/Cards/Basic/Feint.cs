using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using PercyJackson.PercyJacksonCode.Models;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Cards.Basic;

public class Feint : PercyJacksonCard
{
    public Feint() : base(1, CardType.Skill, CardRarity.Basic, TargetType.AnyEnemy)
    {
        WithBlock(5, 2);
        WithKeyword(ComboKeyword);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var cards = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs,
            (card) => !ComboManager.IsComboCard(card), this)).ToList();
        
        if (cards.Count == 0)
            return;
        
        foreach (var card in cards)
        {
            CardCmd.ApplyKeyword(card, ComboKeyword);
        }
    }
}