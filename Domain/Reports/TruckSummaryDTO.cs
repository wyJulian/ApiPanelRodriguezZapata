namespace Domain.Reports
{
    public class TruckSummaryDTO
    {
        public int TruckId { get; set; }
        public required string LicensePlate { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public decimal Profit { get; set; }
    }
}
