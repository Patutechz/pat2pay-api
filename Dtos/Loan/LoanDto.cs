namespace api.Dtos.Loan
{
    public class LoanDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal PrincipalAmount { get; set; }
        public decimal TotalRepayable { get; set; }
        public decimal AmountRepaid { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal InterestRate { get; set; }
        public int TermMonths { get; set; }
        public decimal MonthlyPayment { get; set; }
        public DateTime? DisbursedAt { get; set; }
        public DateTime? MaturityDate { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}