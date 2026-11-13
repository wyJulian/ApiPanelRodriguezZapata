using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.Merge
{
    public class MergeBillingStatementCommand : IRequest<BillingStatementDTO?>
    {
        public int TargetId { get; set; }
        public List<int> SourceIds { get; set; } = new();
    }
}
