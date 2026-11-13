using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.Update
{
    public class UpdateBillingStatementCommand : IRequest<BillingStatementDTO?>
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public int ClientId { get; set; }
        public DateOnly Date { get; set; }
        public DateOnly? FromDate { get; set; }
        public DateOnly? ToDate { get; set; }
        public int? InvoiceId { get; set; }
    }
}
