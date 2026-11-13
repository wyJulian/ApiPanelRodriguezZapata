namespace Domain.Maintenances
{
    public class Maintenance
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public DateOnly Date { get; set; }
        public int? Km { get; set; }
        public required string Type { get; set; }
        public string? System { get; set; }
        public required string Description { get; set; }
        public string? Parts { get; set; }
        public string? Workshop { get; set; }
        public decimal Amount { get; set; }
        public string? ScheduledActivity { get; set; }
        public int? ExpenseId { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
