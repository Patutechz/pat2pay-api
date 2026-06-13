using api.Models;
namespace api.Interfaces
{
    public interface ICardRepository
    {
        Task<List<Card>> GetUserCardsAsync(string userId);
        Task<Card?> GetCardByIdAsync(int cardId, string userId);
        Task<Card> CreateAsync(Card card);
        Task SaveChangesAsync();
    }
}