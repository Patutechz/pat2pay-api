using Microsoft.AspNetCore.Identity;
namespace api.Models
{
    public enum AccountType { Savings, Checking, FixedDeposit }
    public enum AccountStatus { Active, Suspended, Closed }
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public AccountType Type { get; set; }
        public AccountStatus Status { get; set; } = AccountStatus.Active;
        public decimal WalletBalance { get; set; } = 0;
        public string Currency { get; set; } = "USD";
        public string Address { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Investment> Investments { get; set; } = new List<Investment>();
        public List<WalletTransaction> WalletTransactions { get; set; } = new List<WalletTransaction>();
        public List<Card> Cards { get; set; } = new();
        public List<Loan> Loans { get; set; } = new();
    }
}