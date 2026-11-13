namespace Domain.Reports
{
    public class PortfolioDTO
    {
        public decimal Receivable { get; set; }
        public decimal Overdue { get; set; }
        public int PendingInvoiceCount { get; set; }
        public decimal UnbilledAmount { get; set; }
        public int UnbilledTripCount { get; set; }
        public int UnbilledWithoutStatementCount { get; set; }
        public decimal CollectedThisMonth { get; set; }
        public required List<PortfolioInvoiceDTO> Invoices { get; set; }
    }
}
