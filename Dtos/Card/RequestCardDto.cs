using System.ComponentModel.DataAnnotations;
namespace api.Dtos.Card
{
    public class RequestCardDto
    {
        [Required]
        public string CardType { get; set; } = string.Empty; // Debit, Credit, Prepaid

        [Range(100, 100000, ErrorMessage = "Spending limit must be between 100 and 100,000")]
        public decimal SpendingLimit { get; set; } = 5000;
    }
}