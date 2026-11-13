using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.GetPdf
{
    public class GetBillingStatementPdfQuery : IRequest<BillingStatementPdfDTO?>
    {
        public int Id { get; set; }
    }
}
