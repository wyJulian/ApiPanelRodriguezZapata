namespace Domain.BillingStatements
{
    public class BillingStatement
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int ClientId { get; set; }
        public DateOnly Date { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public int? InvoiceId { get; set; }
        public string? LegacyId { get; set; }
        public string? PdfPath { get; set; }
        public string? PdfName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
