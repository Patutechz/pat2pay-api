using System.ComponentModel.DataAnnotations.Schema;

namespace api.Models
{
    public enum TransactionType { Deposit, Withdrawal, Transfer, InvestmentDebit, InvestmentReturn, LoanDisbursement, LoanRepayment }
    public enum TransactionStatus { Pending, Completed, Failed, Reversed }

    [Table("WalletTransactions")]
    public class WalletTransaction
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public TransactionStatus Status { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? Reference { get; set; }
        public decimal BalanceAfter { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public AppUser User { get; set; } = null!;
    }
}