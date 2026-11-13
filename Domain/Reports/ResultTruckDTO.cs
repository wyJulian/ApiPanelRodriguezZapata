namespace Domain.Reports
{
    public class ResultTruckDTO
    {
        public int TruckId { get; set; }
        public required string LicensePlate { get; set; }
        public bool IsActive { get; set; }
        public int TripCount { get; set; }
        public decimal Volume { get; set; }
        public decimal Income { get; set; }
        public decimal Expense { get; set; }
        public decimal Profit { get; set; }
        public int Km { get; set; }
    }
}
