using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Models;

namespace PercyJackson.PercyJacksonCode.Cards.Common;

public class SeeingRed : PercyJacksonCard
{
    public SeeingRed() : base(2, CardType.Skill,
        CardRarity.Common, TargetType.AllEnemies)
    {
        WithVar("Unleash", 4, 1);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await TideManager.Unleash(choiceContext, CombatState, Owner, DynamicVars["Unleash"].IntValue);
    }
}