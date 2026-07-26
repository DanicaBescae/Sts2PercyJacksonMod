using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Cards.Uncommon;

public class FrozenShield : PercyJacksonCard
{
    public FrozenShield() : base(2, CardType.Skill,
        CardRarity.Uncommon, TargetType.Self)
    {
        WithBlock(13, 3);
        WithPower<WoundedPower>(1);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await CommonActions.Apply<FrozenShieldWoundedPower>(choiceContext, Owner.Creature, this,
            DynamicVars["WoundedPower"].BaseValue);
    }
}