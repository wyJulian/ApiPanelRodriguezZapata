using Domain.Reports;
using MediatR;

namespace Application.Portfolio.GetClientStatement
{
    public class GetClientStatementQuery : IRequest<ClientStatementDetailDTO?>
    {
        public int Id { get; set; }
    }
}
