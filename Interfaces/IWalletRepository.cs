using api.Models;

namespace api.Interfaces
{
    public interface IWalletRepository
    {
        Task<AppUser?> GetUserWithTransactionsAsync(string userId);
        Task<AppUser?> GetUserByIdAsync(string userId);
        Task<AppUser?> GetUserByNumberAsync(string accountNumber);
        Task<WalletTransaction> CreateTransactionAsync(WalletTransaction transaction);
        Task<List<WalletTransaction>> GetTransactionsAsync(string userId);
        Task<WalletTransaction?> GetTransactionByIdAsync(string userId, int transactionId);
        Task SaveChangesAsync();
    }
}