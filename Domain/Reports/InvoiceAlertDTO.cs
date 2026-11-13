namespace Domain.Reports
{
    public class InvoiceAlertDTO
    {
        public int InvoiceId { get; set; }
        public required string Number { get; set; }
        public int ClientId { get; set; }
        public required string ClientName { get; set; }
        public decimal Balance { get; set; }
        public int DaysOverdue { get; set; }
        public DateOnly DueDate { get; set; }
    }
}
