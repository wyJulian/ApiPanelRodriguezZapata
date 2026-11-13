namespace Domain.AccountsPayable
{
    public class AccountPayableDTO
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public int? TruckId { get; set; }
        public required string Category { get; set; }
        public string? Description { get; set; }
        public required string Supplier { get; set; }
        public string? SupplierInvoice { get; set; }
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public int? TermDays { get; set; }
        public required string Status { get; set; }
        public DateOnly? PaidDate { get; set; }
        public int? ExpenseId { get; set; }
        public int? WorksiteId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
