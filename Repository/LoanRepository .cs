using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class LoanRepository : ILoanRepository
    {
        private readonly ApplicationDBContext _context;

        public LoanRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Loan>> GetUserLoansAsync(string userId)
        {
            return await _context.Loans
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.CreatedAt)
                .ToListAsync();
        }

        public async Task<Loan?> GetLoanByIdAsync(int loanId, string userId)
        {
            return await _context.Loans
                .FirstOrDefaultAsync(l => l.Id == loanId && l.UserId == userId);
        }

        public async Task<Loan> CreateAsync(Loan loan)
        {
            await _context.Loans.AddAsync(loan);
            await _context.SaveChangesAsync();
            return loan;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}