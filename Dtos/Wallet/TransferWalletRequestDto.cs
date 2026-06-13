using System.ComponentModel.DataAnnotations;
namespace api.Dtos.Wallet
{
    public class TransferWalletRequestDto
    {
        [Required]
        public string ToAccountNumber { get; set; } = string.Empty;
        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }
        public string? Description { get; set; }
    }
}