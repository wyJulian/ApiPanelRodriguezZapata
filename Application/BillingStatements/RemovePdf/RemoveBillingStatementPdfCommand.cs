using MediatR;

namespace Application.BillingStatements.RemovePdf
{
    public class RemoveBillingStatementPdfCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
