using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Loan
{
    public class RepayLoanDto
    {
        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Repayment amount must be greater than 0")]
        public decimal Amount { get; set; }
    }
}