using api.Dtos.Card;
using api.Models;

namespace api.Mappers
{
    public static class CardMappers
    {
        public static CardDto ToCardDto(this Card card)
        {
            return new CardDto
            {
                Id = card.Id,
                MaskedNumber = card.MaskedNumber,
                CardHolderName = card.CardHolderName,
                Type = card.Type.ToString(),
                Status = card.Status.ToString(),
                SpendingLimit = card.SpendingLimit,
                ExpiryDate = card.ExpiryDate.ToString("MM/yy"),
                CreatedAt = card.CreatedAt
            };
        }
        public static Card ToCardFromRequestDto(this RequestCardDto dto, string userId, string cardHolderName)
        {
            var cardType = Enum.Parse<CardType>(dto.CardType, ignoreCase: true);
            var rawNumber = GenerateCardNumber();
            return new Card
            {
                UserId = userId,
                CardNumber = rawNumber,
                MaskedNumber = MaskCardNumber(rawNumber),
                CardHolderName = cardHolderName,
                Type = cardType,
                SpendingLimit = dto.SpendingLimit,
                ExpiryDate = DateTime.UtcNow.AddYears(4)
            };
        }

        private static string GenerateCardNumber()
        {
            var rng = new Random();
            return string.Concat(Enumerable.Range(0, 16).Select(_ => rng.Next(0, 10).ToString()));
        }

        private static string MaskCardNumber(string number)
        {
            return $"**** **** **** {number[^4..]}";
        }
    }
}