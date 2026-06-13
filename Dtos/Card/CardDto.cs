namespace api.Dtos.Card
{
    public class CardDto
    {
        public int Id { get; set; }
        public string MaskedNumber { get; set; } = string.Empty;
        public string CardHolderName { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal SpendingLimit { get; set; }
        public string ExpiryDate { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}