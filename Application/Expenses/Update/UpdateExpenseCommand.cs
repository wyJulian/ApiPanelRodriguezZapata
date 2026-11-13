using Domain.Expenses;
using MediatR;

namespace Application.Expenses.Update
{
    public class UpdateExpenseCommand : IRequest<ExpenseDTO?>
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public int? TruckId { get; set; }
        public required string Category { get; set; }
        public string? Description { get; set; }
        public string? Supplier { get; set; }
        public decimal Amount { get; set; }
        public int? WorksiteId { get; set; }
    }
}
