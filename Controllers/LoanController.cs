using api.Dtos.Loan;
using api.Extensions;
using api.Interfaces;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/loans")]
    [ApiController]
    [Authorize]
    public class LoanController : ControllerBase
    {
        private readonly ILoanRepository _loanRepo;
        private readonly IWalletRepository _walletRepo;

        public LoanController(ILoanRepository loanRepo, IWalletRepository walletRepo)
        {
            _loanRepo = loanRepo;
            _walletRepo = walletRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyLoans()
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var loans = await _loanRepo.GetUserLoansAsync(userId);
            var loanDtos = loans.Select(l => l.ToLoanDto()).ToList();

            return Ok(loanDtos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetLoan([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var loan = await _loanRepo.GetLoanByIdAsync(id, userId);

            if (loan == null)
                return NotFound(new { message = "Loan not found.}" });

            return Ok(loan.ToLoanDto());
        }

        [HttpPost("apply")]
        public async Task<IActionResult> Apply([FromBody] ApplyLoanDto applyDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!Enum.TryParse<LoanType>(applyDto.LoanType, ignoreCase: true, out _))
                return BadRequest(new { message = "Invalid loan type. Must be: Personal, Mortgage, Auto, or Business." });

            var userId = User.GetUserId();

            var loan = applyDto.ToLoanFromApplyDto(userId);
            var created = await _loanRepo.CreateAsync(loan);

            return CreatedAtAction(nameof(GetLoan), new { id = created.Id }, created.ToLoanDto());
        }

        [HttpPost("{id:int}/approve")]
        public async Task<IActionResult> Approve([FromRoute] int id)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var loan = await _loanRepo.GetLoanByIdAsync(id, userId);

            if (loan == null)
                return NotFound(new { message = "Loan not found." });

            if (loan.Status != LoanStatus.Pending)
                return BadRequest(new { message = "Only pending loans can be approved." });

            var user = await _walletRepo.GetUserByIdAsync(userId);

            if (user == null)
                return NotFound(new { message = "User not found." });

            // Disburse loan funds to account
            user.WalletBalance += loan.PrincipalAmount;
            loan.AmountDisbursed = loan.PrincipalAmount;
            loan.Status = LoanStatus.Active;
            loan.DisbursedAt = DateTime.UtcNow;
            loan.MaturityDate = DateTime.UtcNow.AddMonths(loan.TermMonths);

            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = user.Id,
                Type = TransactionType.LoanDisbursement,
                Status = TransactionStatus.Completed,
                Amount = loan.PrincipalAmount,
                BalanceAfter = user.WalletBalance,
                Description = $"Loan disbursement — {loan.Type} loan #{loan.Id}",
                Reference = Guid.NewGuid().ToString("N")[..12].ToUpper()
            });

            await _walletRepo.SaveChangesAsync();
            await _loanRepo.SaveChangesAsync();

            return Ok(loan.ToLoanDto());
        }

        [HttpPost("{id:int}/repay")]
        public async Task<IActionResult> Repay([FromRoute] int id, [FromBody] RepayLoanDto repayDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = User.GetUserId();
            var loan = await _loanRepo.GetLoanByIdAsync(id, userId);

            if (loan == null)
                return NotFound(new { message = "Loan not found." });

            if (loan.Status != LoanStatus.Active)
                return BadRequest(new { message = "Only active loans can be repaid." });

            var outstanding = loan.TotalRepayable - loan.AmountRepaid;
            if (repayDto.Amount > outstanding)
                return BadRequest(new { message = $"Repayment amount exceeds outstanding balance of {outstanding:C}." });

            var fromAccount = await _walletRepo.GetUserByIdAsync(userId);
            if (fromAccount == null)
                return NotFound(new { message = "Source account not found." });

            if (fromAccount.WalletBalance < repayDto.Amount)
                return BadRequest(new { message = $"Insufficient funds. Available: {fromAccount.WalletBalance:C}." });

            // Deduct from account, credit loan
            fromAccount.WalletBalance -= repayDto.Amount;
            loan.AmountRepaid += repayDto.Amount;

            if (loan.AmountRepaid >= loan.TotalRepayable)
                loan.Status = LoanStatus.Repaid;

            await _walletRepo.CreateTransactionAsync(new WalletTransaction
            {
                UserId = fromAccount.Id,
                Type = TransactionType.LoanRepayment,
                Status = TransactionStatus.Completed,
                Amount = repayDto.Amount,
                BalanceAfter = fromAccount.WalletBalance,
                Description = $"Loan repayment — {loan.Type} loan #{loan.Id}",
                Reference = Guid.NewGuid().ToString("N")[..12].ToUpper()
            });

            await _walletRepo.SaveChangesAsync();
            await _loanRepo.SaveChangesAsync();

            return Ok(loan.ToLoanDto());
        }
    }
}