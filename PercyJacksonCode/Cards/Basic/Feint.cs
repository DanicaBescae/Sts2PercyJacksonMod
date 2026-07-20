using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Cards.Basic;

public class Feint : PercyJacksonCard
{
    public Feint() : base(1, CardType.Skill, CardRarity.Basic, TargetType.AnyEnemy)
    {
        WithBlock(3, 2);
        WithPower<WoundedPower>(1, 1);
        WithComboStarter();
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(this, play);
        await PowerCmd.Apply<WoundedPower>(choiceContext, play.Target, DynamicVars["WoundedPower"].BaseValue,
                Owner.Creature, this);
    }
}