namespace Domain.Reports
{
    public class DocumentAlertDTO
    {
        public int DocumentExpirationId { get; set; }
        public int TruckId { get; set; }
        public required string LicensePlate { get; set; }
        public required string Document { get; set; }
        public DateOnly ExpirationDate { get; set; }
        public int DaysToExpire { get; set; }
    }
}
