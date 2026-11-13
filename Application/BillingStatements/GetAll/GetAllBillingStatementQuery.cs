using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.GetAll
{
    public class GetAllBillingStatementQuery : IRequest<List<BillingStatementDTO>>
    {
        public int? ClientId { get; set; }
        public int? InvoiceId { get; set; }
    }
}
