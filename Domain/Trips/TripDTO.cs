namespace Domain.Trips
{
    public class TripDTO
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public int TruckId { get; set; }
        public int ClientId { get; set; }
        public int? WorksiteId { get; set; }
        public int? BillingStatementId { get; set; }
        public int? InvoiceId { get; set; }
        public int? BillingStatementNumber { get; set; }
        public string? InvoiceNumber { get; set; }
        public required string Type { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? DispatchNote { get; set; }
        public required string Material { get; set; }
        public string Unit { get; set; } = "m3";
        public decimal Quantity { get; set; }
        public decimal? Km { get; set; }
        public decimal VolumeM3 { get; set; }
        public decimal PricePerM3 { get; set; }
        public decimal? TripValue { get; set; }
        public bool IsManualPrice { get; set; }
        public decimal Total { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
