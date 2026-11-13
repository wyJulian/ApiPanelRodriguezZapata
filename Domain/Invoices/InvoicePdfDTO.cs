namespace Domain.Invoices
{
    public class InvoicePdfDTO
    {
        public required string FileName { get; set; }
        public required Stream Content { get; set; }
    }
}
