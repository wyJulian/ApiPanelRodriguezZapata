using MediatR;

namespace Application.MonthlyOperations.Delete
{
    public class DeleteMonthlyOperationCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
