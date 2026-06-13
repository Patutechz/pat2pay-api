using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    public enum CardType { Debit, Credit, Prepaid }
    public enum CardStatus { Active, Blocked, Expired }
    [Table("Cards")]
    public class Card
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string MaskedNumber { get; set; } = string.Empty;
        public CardType Type { get; set; }
        public CardStatus Status { get; set; } = CardStatus.Active;
        public string CardHolderName { get; set; } = string.Empty;
        public DateTime ExpiryDate { get; set; }
        public decimal SpendingLimit { get; set; } = 5000;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public AppUser User { get; set; } = null!;
    }
}