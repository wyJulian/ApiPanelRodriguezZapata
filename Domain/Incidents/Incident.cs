namespace Domain.Incidents
{
    public class Incident
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public DateOnly Date { get; set; }
        public required string Text { get; set; }
        public string? ReportedBy { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
