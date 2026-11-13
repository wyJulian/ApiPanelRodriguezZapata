namespace Domain.TruckScheduledMaintenances
{
    public class TruckScheduledMaintenance
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public required string Activity { get; set; }
        public int? IntervalKm { get; set; }
        public int? LastKm { get; set; }
        public int? NextKm { get; set; }
        public DateOnly? Date { get; set; }
        public string? Notes { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
