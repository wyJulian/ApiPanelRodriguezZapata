using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.AttachPdf
{
    public class AttachBillingStatementPdfCommand : IRequest<BillingStatementDTO?>
    {
        public int Id { get; set; }
        public required string FileName { get; set; }
        public long Length { get; set; }
        public required Stream Content { get; set; }
    }
}
