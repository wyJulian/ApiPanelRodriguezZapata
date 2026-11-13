namespace Domain.InvoicePayments
{
    public class InvoicePaymentDTO
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public DateOnly Date { get; set; }
        public decimal Amount { get; set; }
        public string? Note { get; set; }
        public string? RecordedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
