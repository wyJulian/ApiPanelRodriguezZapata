using MediatR;

namespace Application.BillingStatementWorksites.Delete
{
    public class DeleteBillingStatementWorksiteCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
