namespace Domain.Expenses
{
    public class Expense
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public int? TruckId { get; set; }
        public required string Category { get; set; }
        public string? Description { get; set; }
        public string? Supplier { get; set; }
        public string? ReceiptNumber { get; set; }
        public string? PaymentMethod { get; set; }
        public decimal? Subtotal { get; set; }
        public decimal? Tax { get; set; }
        public decimal? Withholding { get; set; }
        public decimal? CreditNote { get; set; }
        public decimal Amount { get; set; }
        public int? WorksiteId { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
