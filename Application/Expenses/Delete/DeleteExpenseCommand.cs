using MediatR;

namespace Application.Expenses.Delete
{
    public class DeleteExpenseCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
