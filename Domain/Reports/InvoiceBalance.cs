namespace Domain.Reports
{
    public class InvoiceBalance
    {
        public int Id { get; set; }
        public required string Number { get; set; }
        public int ClientId { get; set; }
        public DateOnly IssueDate { get; set; }
        public decimal Amount { get; set; }
        public required string Status { get; set; }
        public DateOnly? PaidDate { get; set; }
        public int PaymentCount { get; set; }
        public decimal PaidAmount { get; set; }
        public bool HasPdf { get; set; }
        public string? PdfName { get; set; }
    }
}
