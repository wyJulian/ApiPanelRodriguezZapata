namespace Domain.BillingStatements
{
    public class BillingStatementDTO
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int ClientId { get; set; }
        public DateOnly Date { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public int? InvoiceId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool HasPdf { get; set; }
        public string? PdfName { get; set; }
    }
}
