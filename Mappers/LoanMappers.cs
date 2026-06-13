using api.Dtos.Loan;
using api.Models;

namespace api.Mappers
{
    public static class LoanMappers
    {
        public static LoanDto ToLoanDto(this Loan loan)
        {
            return new LoanDto
            {
                Id = loan.Id,
                Type = loan.Type.ToString(),
                Status = loan.Status.ToString(),
                PrincipalAmount = loan.PrincipalAmount,
                TotalRepayable = loan.TotalRepayable,
                AmountRepaid = loan.AmountRepaid,
                OutstandingBalance = loan.TotalRepayable - loan.AmountRepaid,
                InterestRate = loan.InterestRate,
                TermMonths = loan.TermMonths,
                MonthlyPayment = loan.MonthlyPayment,
                DisbursedAt = loan.DisbursedAt,
                MaturityDate = loan.MaturityDate,
                CreatedAt = loan.CreatedAt
            };
        }

        public static Loan ToLoanFromApplyDto(this ApplyLoanDto dto, string userId)
        {
            var loanType = Enum.Parse<LoanType>(dto.LoanType, ignoreCase: true);
            var interestRate = GetInterestRate(loanType);
            var totalRepayable = dto.PrincipalAmount + (dto.PrincipalAmount * interestRate);
            var monthlyPayment = totalRepayable / dto.TermMonths;

            return new Loan
            {
                UserId = userId,
                Type = loanType,
                Status = LoanStatus.Pending,
                PrincipalAmount = dto.PrincipalAmount,
                TotalRepayable = totalRepayable,
                InterestRate = interestRate,
                TermMonths = dto.TermMonths,
                MonthlyPayment = monthlyPayment
            };
        }

        private static decimal GetInterestRate(LoanType type) => type switch
        {
            LoanType.Personal => 0.15m,
            LoanType.Mortgage => 0.08m,
            LoanType.Auto => 0.10m,
            LoanType.Business => 0.12m,
            _ => 0.15m
        };
    }
}