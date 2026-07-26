using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using PercyJackson.PercyJacksonCode.Extensions;
using PercyJackson.PercyJacksonCode.Models;

namespace PercyJackson.PercyJacksonCode.Cards.Ancient;

public class HighTide: PercyJacksonCard
{
    public HighTide() : base(0, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
    {
        WithTide(2, 1);
        WithVar("Mult", 3);
        WithCalculatedDamage(0,
            (card, _) => card.DynamicVars["Mult"].BaseValue * card.Owner.PlayerCombatState.Tide().MaxTide);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await TideManager.UpdateMaxTide(Owner, DynamicVars["Tide"].IntValue);
        await TideManager.UpdateTide(Owner, DynamicVars["Tide"].IntValue);
        await CommonActions.CardAttack(this, play, play.Target, DynamicVars.CalculatedDamage, ValueProp.Move)
            .Execute(choiceContext);
    }
}