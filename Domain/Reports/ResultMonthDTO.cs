namespace Domain.Reports
{
    public class ResultMonthDTO
    {
        public required string Month { get; set; }
        public int TripCount { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public decimal Profit { get; set; }
        public decimal PreviousProfit { get; set; }
        public decimal Collected { get; set; }
    }
}
