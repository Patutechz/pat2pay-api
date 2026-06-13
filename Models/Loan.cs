using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    public enum LoanStatus { Pending, Approved, Rejected, Active, Repaid, Defaulted }
    public enum LoanType { Personal, Mortgage, Auto, Business }
    [Table("Loans")]
    public class Loan
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public LoanType Type { get; set; }
        public LoanStatus Status { get; set; } = LoanStatus.Pending;
        public decimal PrincipalAmount { get; set; }
        public decimal AmountDisbursed { get; set; }
        public decimal TotalRepayable { get; set; }
        public decimal AmountRepaid { get; set; } = 0;
        public decimal InterestRate { get; set; }
        public int TermMonths { get; set; }
        public decimal MonthlyPayment { get; set; }
        public DateTime? DisbursedAt { get; set; }
        public DateTime? MaturityDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public AppUser User { get; set; } = null!;
    }
}