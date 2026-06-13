using api.Models;

namespace api.Interfaces
{
    public interface ILoanRepository
    {
        Task<List<Loan>> GetUserLoansAsync(string userId);
        Task<Loan?> GetLoanByIdAsync(int loanId, string userId);
        Task<Loan> CreateAsync(Loan loan);
        Task SaveChangesAsync();
    }
}