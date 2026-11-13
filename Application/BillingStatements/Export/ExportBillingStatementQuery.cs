using Domain.BillingStatements;
using MediatR;

namespace Application.BillingStatements.Export
{
    public class ExportBillingStatementQuery : IRequest<BillingStatementExcelDTO?>
    {
        public int Id { get; set; }
    }
}
