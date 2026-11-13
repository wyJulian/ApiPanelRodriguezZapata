using Domain.Expenses;
using MediatR;

namespace Application.Expenses.GetAll
{
    public class GetAllExpenseQuery : IRequest<List<ExpenseDTO>>
    {
        public int? TruckId { get; set; }
        public int? WorksiteId { get; set; }
    }
}
