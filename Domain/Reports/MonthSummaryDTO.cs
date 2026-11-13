namespace Domain.Reports
{
    public class MonthSummaryDTO
    {
        public required string Month { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
    }
}
