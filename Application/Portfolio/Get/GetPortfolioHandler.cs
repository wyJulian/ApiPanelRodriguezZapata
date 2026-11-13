using Domain.Clients;
using Domain.Reports;
using MediatR;

namespace Application.Portfolio.Get
{
    public class GetPortfolioHandler : IRequestHandler<GetPortfolioQuery, PortfolioDTO>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IClientRepository _clientRepository;

        public GetPortfolioHandler(IReportRepository reportRepository, IClientRepository clientRepository)
        {
            _reportRepository = reportRepository;
            _clientRepository = clientRepository;
        }

        public async Task<PortfolioDTO> Handle(GetPortfolioQuery request, CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Bogota")));
            var monthStart = new DateOnly(today.Year, today.Month, 1);

            var balances = await _reportRepository.GetInvoiceBalancesAsync();
            var clientNames = (await _clientRepository.GetAllClientsAsync()).ToDictionary(x => x.Id, x => x.Name);
            var unbilled = await _reportRepository.GetUnbilledTripsAsync();
            var collected = await _reportRepository.GetCollectedByMonthAsync(monthStart, monthStart.AddMonths(1));

            var invoices = balances.Select(x =>
            {
                var due = x.IssueDate.AddDays(30);
                var paid = x.Status == "paid";
                return new PortfolioInvoiceDTO
                {
                    Id = x.Id,
                    Number = x.Number,
                    ClientId = x.ClientId,
                    ClientName = clientNames.GetValueOrDefault(x.ClientId) ?? "",
                    IssueDate = x.IssueDate,
                    DueDate = due,
                    Amount = x.Amount,
                    PaidAmount = x.PaidAmount,
                    Balance = paid ? 0 : Math.Max(0, x.Amount - x.PaidAmount),
                    State = paid ? "paid" : due < today ? "overdue" : "pending",
                    DaysToDue = due.DayNumber - today.DayNumber,
                    PaymentCount = x.PaymentCount,
                    PaidDate = x.PaidDate,
                    HasPdf = x.HasPdf,
                    PdfName = x.PdfName
                };
            })
            .OrderBy(x => x.State == "overdue" ? 0 : x.State == "pending" ? 1 : 2)
            .ThenByDescending(x => x.IssueDate)
            .ToList();

            var pending = invoices.Where(x => x.State != "paid").ToList();

            return new PortfolioDTO
            {
                Receivable = pending.Sum(x => x.Balance),
                Overdue = pending.Where(x => x.State == "overdue").Sum(x => x.Balance),
                PendingInvoiceCount = pending.Count,
                UnbilledAmount = unbilled.Amount,
                UnbilledTripCount = unbilled.Count,
                UnbilledWithoutStatementCount = unbilled.WithoutStatementCount,
                CollectedThisMonth = collected.Sum(x => x.Amount),
                Invoices = invoices
            };
        }
    }
}
