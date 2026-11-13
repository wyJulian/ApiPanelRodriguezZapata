using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.GetById
{
    public class GetBillingStatementByIdQuery : IRequest<BillingStatementDTO?>
    {
        public int Id { get; set; }
    }
}
