namespace Domain.Reports
{
    public class ClientStatementPaymentDTO
    {
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
    }
}
