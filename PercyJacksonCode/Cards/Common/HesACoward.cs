using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Cards.Common;

public class HesACoward: PercyJacksonCard
{
    public HesACoward() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(3, 1);
        WithVar("HitCount", 2);
        WithPower<StrengthPower>(1);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<HesACowardPower>(choiceContext, Owner.Creature,
            DynamicVars["StrengthPower"].BaseValue,
            Owner.Creature, this);
        await PowerCmd.Apply<HesACowardPower>(choiceContext, play.Target, DynamicVars["StrengthPower"].BaseValue,
            Owner.Creature, this);
        await CommonActions.CardAttack(this, play, hitCount: DynamicVars["HitCount"].IntValue).Execute(choiceContext);
    }
}