using MediatR;

namespace Application.BillingStatements.Delete
{
    public class DeleteBillingStatementCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
