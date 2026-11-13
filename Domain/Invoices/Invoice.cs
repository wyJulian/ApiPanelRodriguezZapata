namespace Domain.Invoices
{
    public class Invoice
    {
        public int Id { get; set; }
        public required string Number { get; set; }
        public int ClientId { get; set; }
        public DateOnly IssueDate { get; set; }
        public decimal Amount { get; set; }
        public required string Status { get; set; }
        public DateOnly? PaidDate { get; set; }
        public string? LegacyId { get; set; }
        public string? PdfPath { get; set; }
        public string? PdfName { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
