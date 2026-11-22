namespace Domain.Reports
{
    public class ClientStatementDTO
    {
        public int ClientId { get; set; }
        public required string ClientName { get; set; }
        public decimal Unbilled { get; set; }
        public int UnbilledStatementCount { get; set; }
        public decimal WithoutStatement { get; set; }
        public decimal Billed { get; set; }
        public decimal Paid { get; set; }
        public decimal Total { get; set; }
        public decimal Balance { get; set; }
        public int InvoiceCount { get; set; }
    }
}
