using Domain.BillingStatements;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.Create
{
    public class CreateBillingStatementWorksiteCommand : IRequest<BillingStatementWorksiteDTO>
    {
        public int BillingStatementId { get; set; }
        public int WorksiteId { get; set; }
    }
}
