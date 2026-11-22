namespace Domain.Reports
{
    public class ClientStatementInvoiceDTO
    {
        public int Id { get; set; }
        public required string Number { get; set; }
        public DateOnly IssueDate { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal Balance { get; set; }
        public required string State { get; set; }
        public required List<ClientStatementPaymentDTO> Payments { get; set; }
    }
}
