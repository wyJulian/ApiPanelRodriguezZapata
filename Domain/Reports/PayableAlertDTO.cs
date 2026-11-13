namespace Domain.Reports
{
    public class PayableAlertDTO
    {
        public int AccountPayableId { get; set; }
        public required string Supplier { get; set; }
        public string? SupplierInvoice { get; set; }
        public decimal Amount { get; set; }
        public int DaysToDue { get; set; }
        public DateOnly DueDate { get; set; }
    }
}
