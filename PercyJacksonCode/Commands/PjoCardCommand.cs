using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using PercyJackson.PercyJacksonCode.Cards;
using PercyJackson.PercyJacksonCode.Extensions;

namespace PercyJackson.PercyJacksonCode.Commands;

public static class PjoCardCommand
{
    public static async Task Float(PlayerChoiceContext choiceContext, Player player, CardModel cardModel,
        CardPlay? cardPlay)
    {
        cardModel.AddKeyword(PercyJacksonCard.FloatKeyword);
        await Task.CompletedTask;
    }
}