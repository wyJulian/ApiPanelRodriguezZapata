using Domain.BillingStatements;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.GetAll
{
    public class GetAllBillingStatementWorksiteQuery : IRequest<List<BillingStatementWorksiteDTO>>
    {
        public int? BillingStatementId { get; set; }
        public int? WorksiteId { get; set; }
    }
}
