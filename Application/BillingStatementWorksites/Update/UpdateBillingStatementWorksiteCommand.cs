using Domain.BillingStatements;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.Update
{
    public class UpdateBillingStatementWorksiteCommand : IRequest<BillingStatementWorksiteDTO?>
    {
        public int Id { get; set; }
        public int BillingStatementId { get; set; }
        public int WorksiteId { get; set; }
    }
}
