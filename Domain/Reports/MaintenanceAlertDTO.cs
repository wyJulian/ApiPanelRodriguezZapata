namespace Domain.Reports
{
    public class MaintenanceAlertDTO
    {
        public int TruckId { get; set; }
        public required string LicensePlate { get; set; }
        public required string Kind { get; set; }
        public required string Title { get; set; }
        public bool Overdue { get; set; }
        public int? KmRemaining { get; set; }
        public int? DaysRemaining { get; set; }
    }
}
