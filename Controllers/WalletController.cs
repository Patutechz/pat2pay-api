using api.Dtos.Wallet;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/wallet")]
    [ApiController]
    [Authorize]
    public class WalletController : ControllerBase
    {
        private readonly IWalletRepository _walletRepo;

        public WalletController(IWalletRepository walletRepo)
        {
            _walletRepo = walletRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetWallet()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _walletRepo.GetUserWithTransactionsAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });
            // new { message = "Invalid email" }

            return Ok(user.ToWalletDto());
        }

        [HttpPost("fund")]
        public async Task<IActionResult> Fund([FromBody] FundWalletRequestDto fundDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _walletRepo.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            user.WalletBalance += fundDto.Amount;

            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = userId,
                Amount = fundDto.Amount,
                Type = TransactionType.Deposit,
                Status = TransactionStatus.Completed,
                Description = $"Wallet funded with {fundDto.Amount:C}",
                Reference = Guid.NewGuid().ToString("N")[..12].ToUpper(),
                BalanceAfter = user.WalletBalance
            });

            await _walletRepo.SaveChangesAsync();

            var updatedUser = await _walletRepo.GetUserWithTransactionsAsync(userId);
            return Ok(updatedUser!.ToWalletDto());
        }

        [HttpPost("withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] WithdrawWalletRequestDto withdrawDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var user = await _walletRepo.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            if (user.WalletBalance < withdrawDto.Amount)
                return BadRequest(new { message = $"Insufficient wallet balance. Available: {user.WalletBalance:C}." });

            user.WalletBalance -= withdrawDto.Amount;

            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = userId,
                Amount = withdrawDto.Amount,
                Type = TransactionType.Withdrawal,
                Status = TransactionStatus.Completed,
                Description = $"Withdrawal of {withdrawDto.Amount:C}",
                Reference = Guid.NewGuid().ToString("N")[..12].ToUpper(),
                BalanceAfter = user.WalletBalance
            });

            await _walletRepo.SaveChangesAsync();

            var updatedUser = await _walletRepo.GetUserWithTransactionsAsync(userId);
            return Ok(updatedUser!.ToWalletDto());
        }

        [HttpPost("transfer")]
        public async Task<IActionResult> Transfer([FromBody] TransferWalletRequestDto transferDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var fromAccount = await _walletRepo.GetUserByIdAsync(userId);

            if (fromAccount == null)
                return NotFound(new { message = "Source account not found." });

            if (fromAccount.AccountNumber == transferDto.ToAccountNumber)
                return BadRequest(new { message = "Cannot transfer to the same account." });

            var toAccount = await _walletRepo.GetUserByNumberAsync(transferDto.ToAccountNumber);
            if (toAccount == null)
                return NotFound(new { message = "Destination account not found." });

            if (fromAccount.WalletBalance < transferDto.Amount)
                return BadRequest(new { message = $"Insufficient funds. Available balance: {fromAccount.WalletBalance:C}." });

            var reference = Guid.NewGuid().ToString("N")[..12].ToUpper();

            // Debit source
            fromAccount.WalletBalance -= transferDto.Amount;
            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = fromAccount.Id,
                Amount = transferDto.Amount,
                Type = TransactionType.Transfer,
                Status = TransactionStatus.Completed,
                Description = $"Transfer to {toAccount.FirstName} {toAccount.LastName}",
                Reference = reference,
                BalanceAfter = fromAccount.WalletBalance
            });

            // Credit destination
            toAccount.WalletBalance += transferDto.Amount;
            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = toAccount.Id,
                Amount = transferDto.Amount,
                Type = TransactionType.Deposit,
                Status = TransactionStatus.Completed,
                Description = $"Transfer from {fromAccount.FirstName} {fromAccount.LastName}",
                 Reference = reference,
                BalanceAfter = toAccount.WalletBalance
            });

            await _walletRepo.SaveChangesAsync();


            return Ok(new TransferWalletResultDto
            {
                Reference = reference,
                FromAccount = fromAccount.AccountNumber,
                ToAccount = toAccount.AccountNumber,
                Amount = transferDto.Amount,
                NewBalance = fromAccount.WalletBalance,
                Status = "Completed",
                CreatedAt = DateTime.UtcNow
            });
        }

        [HttpGet("transactions")]
        public async Task<IActionResult> GetMyInvestments()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var transactions = await _walletRepo.GetTransactionsAsync(userId);
            // var transactionDtos = transactions.Select(t => t.ToWalletTransactionDto).ToList();
            return Ok(transactions);
        }

        [HttpGet("transactions/{id:int}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var transaction = await _walletRepo.GetTransactionByIdAsync(userId, id);

            if (transaction == null)
                return NotFound(new { message = "Transaction not found." });

            return Ok(transaction.ToWalletTransactionDto());
        }
    }
}