using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace PercyJackson.PercyJacksonCode.Cards.Uncommon;

public class Underdog: PercyJacksonCard
{
    public Underdog() : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithDamage(5, 2);
    }

    protected override bool ShouldGlowGoldInternal => DynamicVars.Damage.PreviewValue > 10;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var hits = DynamicVars.Damage.PreviewValue > 10 ? 2 : 1;
        await CommonActions.CardAttack(this, play, hitCount: hits).Execute(choiceContext);
    }
}