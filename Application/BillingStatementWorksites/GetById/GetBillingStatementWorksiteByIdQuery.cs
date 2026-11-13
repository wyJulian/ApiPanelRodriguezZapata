using Domain.BillingStatements;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.GetById
{
    public class GetBillingStatementWorksiteByIdQuery : IRequest<BillingStatementWorksiteDTO?>
    {
        public int Id { get; set; }
    }
}
