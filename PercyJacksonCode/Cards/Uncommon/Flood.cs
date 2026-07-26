using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Cards.Uncommon;

public class Flood : PercyJacksonCard
{
    public Flood() : base(1, CardType.Power,
        CardRarity.Uncommon, TargetType.Self)
    {
        WithVar("PowDamage", 6, 3);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.Apply<FloodPower>(choiceContext, Owner.Creature, this,
            DynamicVars["PowDamage"].BaseValue);
    }
}