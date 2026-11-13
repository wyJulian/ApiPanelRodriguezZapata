using Domain.Expenses;
using MediatR;

namespace Application.Expenses.GetById
{
    public class GetExpenseByIdQuery : IRequest<ExpenseDTO?>
    {
        public int Id { get; set; }
    }
}
