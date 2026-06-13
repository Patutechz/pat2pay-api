using api.Dtos.Card;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace api.Controllers
{
    [Route("api/cards")]
    [ApiController]
    [Authorize]
    public class CardController : ControllerBase
    {
        private readonly ICardRepository _cardRepo;
        private readonly IWalletRepository _walletRepo;
        private readonly UserManager<AppUser> _userManager;

        public CardController(ICardRepository cardRepo, IWalletRepository walletRepo, UserManager<AppUser> userManager)
        {
            _cardRepo = cardRepo;
            _walletRepo = walletRepo;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyCards()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var cards = await _cardRepo.GetUserCardsAsync(userId);
            var cardDtos = cards.Select(c => c.ToCardDto()).ToList();

            return Ok(cardDtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCard([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var card = await _cardRepo.GetCardByIdAsync(id, userId);

            if (card == null)
                return NotFound(new { message = "Card not found." });

            return Ok(card.ToCardDto());
        }

        [HttpPost]
        public async Task<IActionResult> RequestCard([FromBody] RequestCardDto requestDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!Enum.TryParse<CardType>(requestDto.CardType, ignoreCase: true, out _))
                return BadRequest(new { message = "Invalid card type. Must be: Debit, Credit, or Prepaid." });

            var userId = User.GetUserId();

            var user = await _userManager.FindByIdAsync(userId);
            var cardHolderName = $"{user!.FirstName} {user.LastName}".ToUpper();

            var card = requestDto.ToCardFromRequestDto(userId, cardHolderName);
            var created = await _cardRepo.CreateAsync(card);

            return CreatedAtAction(nameof(GetCard), new { id = created.Id }, created.ToCardDto());
        }


        [HttpPatch("{id:int}/status")]
        public async Task<IActionResult> UpdateCardStatus([FromRoute] int id, [FromBody] UpdateCardStatusDto statusDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!Enum.TryParse<CardStatus>(statusDto.Status, ignoreCase: true, out var newStatus))
                return BadRequest(new { message = "Invalid status. Must be: Active or Blocked." });

            var userId = User.GetUserId();
            var card = await _cardRepo.GetCardByIdAsync(id, userId);

            if (card == null)
                return NotFound(new { message = "Card not found." });

            if (card.Status == CardStatus.Expired)
                return BadRequest(new { message = "Cannot update an expired card." });

            card.Status = newStatus;
            await _cardRepo.SaveChangesAsync();

            return Ok(card.ToCardDto());
        }
    }
}