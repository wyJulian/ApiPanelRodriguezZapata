namespace Domain.Incidents
{
    public class IncidentDTO
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public DateOnly Date { get; set; }
        public required string Text { get; set; }
        public string? ReportedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
