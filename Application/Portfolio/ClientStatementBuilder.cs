using Domain.BillingStatements;
using Domain.Clients;
using Domain.InvoicePayments;
using Domain.Invoices;
using Domain.Reports;
using Domain.Trips;
using Domain.Worksites;

namespace Application.Portfolio
{
    public class ClientStatementBuilder
    {
        private const string NoWorksite = "Sin obra";

        private readonly IClientRepository _clientRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementRepository _statementRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IInvoicePaymentRepository _paymentRepository;
        private readonly IWorksiteRepository _worksiteRepository;

        public ClientStatementBuilder(IClientRepository clientRepository, ITripRepository tripRepository, IBillingStatementRepository statementRepository, IInvoiceRepository invoiceRepository, IInvoicePaymentRepository paymentRepository, IWorksiteRepository worksiteRepository)
        {
            _clientRepository = clientRepository;
            _tripRepository = tripRepository;
            _statementRepository = statementRepository;
            _invoiceRepository = invoiceRepository;
            _paymentRepository = paymentRepository;
            _worksiteRepository = worksiteRepository;
        }

        public static DateOnly Today() => DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Bogota")));

        public async Task<List<ClientStatementDetailDTO>> BuildAsync(int? clientId = null)
        {
            var today = Today();
            var clients = (await _clientRepository.GetAllClientsAsync()).Where(x => !clientId.HasValue || x.Id == clientId).ToList();
            var trips = (await _tripRepository.GetAllTripsAsync(clientId: clientId)).ToLookup(x => x.ClientId);
            var statements = (await _statementRepository.GetAllBillingStatementsAsync(clientId)).ToLookup(x => x.ClientId);
            var invoices = (await _invoiceRepository.GetAllInvoicesAsync(clientId)).ToLookup(x => x.ClientId);
            var payments = (await _paymentRepository.GetAllInvoicePaymentsAsync()).ToLookup(x => x.InvoiceId);
            var worksiteNames = (await _worksiteRepository.GetAllWorksitesAsync(clientId)).ToDictionary(x => x.Id, x => x.Name);

            string WorksiteName(Trip trip) => trip.WorksiteId.HasValue ? worksiteNames.GetValueOrDefault(trip.WorksiteId.Value) ?? NoWorksite : NoWorksite;

            var result = new List<ClientStatementDetailDTO>();
            foreach (var client in clients)
            {
                var clientTrips = trips[client.Id].ToList();
                var unbilledTrips = clientTrips.Where(t => t.InvoiceId == null && t.BillingStatementId != null).ToList();
                var looseTrips = clientTrips.Where(t => t.InvoiceId == null && t.BillingStatementId == null).ToList();

                var invoiceList = invoices[client.Id]
                    .OrderByDescending(i => i.IssueDate)
                    .ThenByDescending(i => i.Id)
                    .Select(i =>
                    {
                        var list = payments[i.Id]
                            .OrderBy(p => p.Date)
                            .ThenBy(p => p.Id)
                            .Select(p => new ClientStatementPaymentDTO { Date = p.Date, Amount = p.Amount, Note = p.Note })
                            .ToList();
                        var paid = i.Status == "paid" ? i.Amount : Math.Min(list.Sum(p => p.Amount), i.Amount);
                        var due = i.IssueDate.AddDays(30);
                        return new ClientStatementInvoiceDTO
                        {
                            Id = i.Id,
                            Number = i.Number,
                            IssueDate = i.IssueDate,
                            DueDate = due,
                            Amount = i.Amount,
                            PaidAmount = paid,
                            Balance = i.Amount - paid,
                            State = i.Status == "paid" ? "paid" : due < today ? "overdue" : "pending",
                            Payments = list
                        };
                    })
                    .ToList();

                var statementList = statements[client.Id]
                    .Where(s => s.InvoiceId == null)
                    .OrderBy(s => s.Number)
                    .Select(s =>
                    {
                        var own = unbilledTrips.Where(t => t.BillingStatementId == s.Id).ToList();
                        return new ClientStatementRelationDTO
                        {
                            Id = s.Id,
                            Number = s.Number,
                            Date = s.Date,
                            Worksites = string.Join(", ", own.Select(WorksiteName).Distinct().OrderBy(x => x, StringComparer.CurrentCulture)),
                            TripCount = own.Count,
                            Total = own.Sum(t => t.Total)
                        };
                    })
                    .ToList();

                var worksiteList = clientTrips
                    .GroupBy(WorksiteName)
                    .OrderBy(g => g.Key, StringComparer.CurrentCulture)
                    .Select(g => new ClientStatementWorksiteDTO
                    {
                        Name = g.Key,
                        Unbilled = g.Where(t => t.InvoiceId == null && t.BillingStatementId != null).Sum(t => t.Total),
                        WithoutStatement = g.Where(t => t.InvoiceId == null && t.BillingStatementId == null).Sum(t => t.Total),
                        Billed = g.Where(t => t.InvoiceId != null).Sum(t => t.Total)
                    })
                    .ToList();

                var unbilled = unbilledTrips.Sum(t => t.Total);
                var billed = invoiceList.Sum(i => i.Amount);
                var paidTotal = invoiceList.Sum(i => i.PaidAmount);
                result.Add(new ClientStatementDetailDTO
                {
                    ClientId = client.Id,
                    ClientName = client.Name,
                    TaxId = client.TaxId,
                    Unbilled = unbilled,
                    UnbilledStatementCount = statementList.Count,
                    WithoutStatement = looseTrips.Sum(t => t.Total),
                    Billed = billed,
                    Paid = paidTotal,
                    Total = unbilled + billed,
                    Balance = unbilled + billed - paidTotal,
                    InvoiceCount = invoiceList.Count,
                    Worksites = worksiteList,
                    Statements = statementList,
                    Invoices = invoiceList
                });
            }

            return result;
        }
    }
}
