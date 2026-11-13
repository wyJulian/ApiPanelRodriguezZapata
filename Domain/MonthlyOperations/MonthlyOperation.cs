namespace Domain.MonthlyOperations
{
    public class MonthlyOperation
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public DateOnly Month { get; set; }
        public int? StartKm { get; set; }
        public int? EndKm { get; set; }
        public decimal? Gallons { get; set; }
        public int? Days { get; set; }
        public decimal? Hours { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
