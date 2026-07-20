using MegaCrit.Sts2.Core.Models;
using PercyJackson.PercyJacksonCode.Fields;

namespace PercyJackson.PercyJacksonCode.Extensions;

public static class CardModelExtensions
{
    public class PercyJacksonCardModifier(CardModel card)
    {
        public bool Floating { get; set; }
    }

    extension(CardModel cardModel)
    {
        public PercyJacksonCardModifier GetCardModelModifier()
        {
            return PercyJacksonFields.Modifier[cardModel];
        }
        
        public bool IsFloating()
        {
            return cardModel.GetCardModelModifier().Floating;
        }
    }
}