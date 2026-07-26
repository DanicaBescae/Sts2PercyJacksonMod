using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PercyJackson.PercyJacksonCode.Extensions;
using PercyJackson.PercyJacksonCode.Models;

namespace PercyJackson.PercyJacksonCode.Cards.Rare;

public class Whirlpool: PercyJacksonCard
{
    public Whirlpool() : base(3, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
        WithUnleash(0, isAction: false);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await TideManager.Unleash(choiceContext, CombatState, Owner, Owner.PlayerCombatState.Tide().CurrentTide);
    }
}