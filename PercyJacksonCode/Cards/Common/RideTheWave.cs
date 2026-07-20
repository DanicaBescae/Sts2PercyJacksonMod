using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using PercyJackson.PercyJacksonCode.Extensions;
using PercyJackson.PercyJacksonCode.Models;

namespace PercyJackson.PercyJacksonCode.Cards.Common;


public class RideTheWave: PercyJacksonCard
{
    public RideTheWave() : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
        WithTide(3);
        WithVar("ThisTurnCards", 1);
        WithVar("NextTurnCards", 1, 1);
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await TideManager.UpdateTide(Owner, DynamicVars["Tide"].IntValue);
        await CardPileCmd.Draw(choiceContext, DynamicVars["ThisTurnCards"].BaseValue, Owner);
        await PowerCmd.Apply<DrawCardsNextTurnPower>(choiceContext, Owner.Creature,
            DynamicVars["NextTurnCards"].IntValue,
            Owner.Creature, this);
    }
}