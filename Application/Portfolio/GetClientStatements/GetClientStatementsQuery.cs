using Domain.Reports;
using MediatR;

namespace Application.Portfolio.GetClientStatements
{
    public class GetClientStatementsQuery : IRequest<List<ClientStatementDTO>>
    {
    }
}
