using Domain.Reports;
using MediatR;

namespace Application.Portfolio.GetClientStatements
{
    public class GetClientStatementsHandler : IRequestHandler<GetClientStatementsQuery, List<ClientStatementDTO>>
    {
        private readonly ClientStatementBuilder _builder;

        public GetClientStatementsHandler(ClientStatementBuilder builder)
        {
            _builder = builder;
        }

        public async Task<List<ClientStatementDTO>> Handle(GetClientStatementsQuery request, CancellationToken cancellationToken)
        {
            return (await _builder.BuildAsync())
                .Where(x => x.Unbilled > 0 || x.WithoutStatement > 0 || x.InvoiceCount > 0)
                .OrderByDescending(x => x.Balance)
                .ThenBy(x => x.ClientName, StringComparer.CurrentCulture)
                .Select(x => new ClientStatementDTO
                {
                    ClientId = x.ClientId,
                    ClientName = x.ClientName,
                    Unbilled = x.Unbilled,
                    UnbilledStatementCount = x.UnbilledStatementCount,
                    WithoutStatement = x.WithoutStatement,
                    Billed = x.Billed,
                    Paid = x.Paid,
                    Total = x.Total,
                    Balance = x.Balance,
                    InvoiceCount = x.InvoiceCount
                })
                .ToList();
        }
    }
}
