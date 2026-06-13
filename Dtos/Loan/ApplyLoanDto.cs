using System.ComponentModel.DataAnnotations;

namespace api.Dtos.Loan
{
    public class ApplyLoanDto
    {
        [Required]
        public string LoanType { get; set; } = string.Empty; // Personal, Mortgage, Auto, Business

        [Required]
        [Range(500, 10000000, ErrorMessage = "Loan amount must be between 500 and 10,000,000")]
        public decimal PrincipalAmount { get; set; }

        [Required]
        [Range(3, 360, ErrorMessage = "Loan term must be between 3 and 360 months")]
        public int TermMonths { get; set; }
    }
}