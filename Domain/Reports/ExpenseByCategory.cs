namespace Domain.Reports
{
    public class ExpenseByCategory
    {
        public required string Category { get; set; }
        public int? TruckId { get; set; }
        public decimal Amount { get; set; }
    }
}
