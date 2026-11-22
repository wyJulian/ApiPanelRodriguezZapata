using Domain.Reports;
using MediatR;

namespace Application.Portfolio.ExportClientStatement
{
    public class ExportClientStatementQuery : IRequest<ClientStatementExcelDTO?>
    {
        public int Id { get; set; }
    }
}
