using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Powers;

namespace PercyJackson.PercyJacksonCode.Cards.Rare;

public class DoubleWavePunch : PercyJacksonCard
{
    public DoubleWavePunch() : base(2, CardType.Power,
        CardRarity.Rare, TargetType.Self)
    {
        WithUnleash(0, isAction: false);
        WithCostUpgradeBy(-1);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<DoubleWavePunchPower>(choiceContext, Owner.Creature, 1, Owner.Creature, this);
    }
}