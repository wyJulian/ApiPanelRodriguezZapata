namespace Domain.Reports
{
    public class PortfolioInvoiceDTO
    {
        public int Id { get; set; }
        public required string Number { get; set; }
        public int ClientId { get; set; }
        public required string ClientName { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Balance { get; set; }
        public required string State { get; set; }
        public int DaysToDue { get; set; }
        public int PaymentCount { get; set; }
        public DateOnly? PaidDate { get; set; }
        public bool HasPdf { get; set; }
        public string? PdfName { get; set; }
    }
}
