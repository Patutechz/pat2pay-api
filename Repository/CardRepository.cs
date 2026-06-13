using api.Data;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class CardRepository : ICardRepository
    {
        private readonly ApplicationDBContext _context;

        public CardRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Card>> GetUserCardsAsync(string userId)
        {
            return await _context.Cards
                .Where(c => c.UserId == userId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<Card?> GetCardByIdAsync(int cardId, string userId)
        {
            return await _context.Cards
                .FirstOrDefaultAsync(c => c.Id == cardId && c.UserId == userId);
        }

        public async Task<Card> CreateAsync(Card card)
        {
            await _context.Cards.AddAsync(card);
            await _context.SaveChangesAsync();
            return card;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}