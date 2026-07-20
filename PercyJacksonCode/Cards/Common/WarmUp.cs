using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace PercyJackson.PercyJacksonCode.Cards.Common;

public class WarmUp: PercyJacksonCard
{
    public WarmUp() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithComboStarter();
        WithPower<DexterityPower>(1);
        WithDamage(4, 2);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await PowerCmd.Apply<DexterityPower>(choiceContext, Owner.Creature, DynamicVars["VulnerablePower"].IntValue,
            Owner.Creature, this);
    }
}