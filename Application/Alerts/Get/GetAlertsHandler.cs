using Domain.AccountsPayable;
using Domain.Clients;
using Domain.DocumentExpirations;
using Domain.Reports;
using Domain.Trucks;
using MediatR;
using Domain.TruckScheduledMaintenances;
using Domain.TruckTires;

namespace Application.Alerts.Get
{
    public class GetAlertsHandler : IRequestHandler<GetAlertsQuery, AlertsDTO>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IDocumentExpirationRepository _documentRepository;
        private readonly IAccountPayableRepository _accountPayableRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly ITruckScheduledMaintenanceRepository _maintenanceRepository;
        private readonly ITruckTireRepository _tireRepository;
        private readonly IClientRepository _clientRepository;

        public GetAlertsHandler(IReportRepository reportRepository, IDocumentExpirationRepository documentRepository, IAccountPayableRepository accountPayableRepository, ITruckRepository truckRepository, ITruckScheduledMaintenanceRepository maintenanceRepository, ITruckTireRepository tireRepository, IClientRepository clientRepository)
        {
            _reportRepository = reportRepository;
            _documentRepository = documentRepository;
            _accountPayableRepository = accountPayableRepository;
            _truckRepository = truckRepository;
            _maintenanceRepository = maintenanceRepository;
            _tireRepository = tireRepository;
            _clientRepository = clientRepository;
        }

        public async Task<AlertsDTO> Handle(GetAlertsQuery request, CancellationToken cancellationToken)
        {
            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Bogota")));

            var trucks = await _truckRepository.GetAllTrucksAsync();
            var plates = trucks.ToDictionary(x => x.Id, x => x.LicensePlate);
            var clientNames = (await _clientRepository.GetAllClientsAsync()).ToDictionary(x => x.Id, x => x.Name);

            var invoices = (await _reportRepository.GetInvoiceBalancesAsync())
                .Where(x => x.Status != "paid" && x.IssueDate.AddDays(30) < today)
                .Select(x => new InvoiceAlertDTO
                {
                    InvoiceId = x.Id,
                    Number = x.Number,
                    ClientId = x.ClientId,
                    ClientName = clientNames.GetValueOrDefault(x.ClientId) ?? "",
                    Balance = Math.Max(0, x.Amount - x.PaidAmount),
                    DueDate = x.IssueDate.AddDays(30),
                    DaysOverdue = today.DayNumber - x.IssueDate.AddDays(30).DayNumber
                })
                .OrderByDescending(x => x.DaysOverdue)
                .ToList();

            var payables = (await _accountPayableRepository.GetAllAccountPayablesAsync())
                .Where(x => x.Status != "paid" && x.Date.AddDays(x.TermDays ?? 0).DayNumber - today.DayNumber <= 7)
                .Select(x => new PayableAlertDTO
                {
                    AccountPayableId = x.Id,
                    Supplier = x.Supplier,
                    SupplierInvoice = x.SupplierInvoice,
                    Amount = x.Amount,
                    DueDate = x.Date.AddDays(x.TermDays ?? 0),
                    DaysToDue = x.Date.AddDays(x.TermDays ?? 0).DayNumber - today.DayNumber
                })
                .OrderBy(x => x.DaysToDue)
                .ToList();

            var documents = (await _documentRepository.GetAllDocumentExpirationsAsync())
                .Where(x => x.ExpirationDate.DayNumber - today.DayNumber <= 30)
                .Select(x => new DocumentAlertDTO
                {
                    DocumentExpirationId = x.Id,
                    TruckId = x.TruckId,
                    LicensePlate = plates.GetValueOrDefault(x.TruckId) ?? "",
                    Document = x.Document,
                    ExpirationDate = x.ExpirationDate,
                    DaysToExpire = x.ExpirationDate.DayNumber - today.DayNumber
                })
                .OrderBy(x => x.DaysToExpire)
                .ToList();

            var active = trucks.Where(x => x.IsActive).ToDictionary(x => x.Id);
            var maintenance = new List<MaintenanceAlertDTO>();

            foreach (var item in await _maintenanceRepository.GetAllTruckScheduledMaintenancesAsync())
            {
                if (!active.TryGetValue(item.TruckId, out var truck))
                {
                    continue;
                }

                var km = truck.CurrentKm ?? 0;
                int? kmRemaining = km > 0 && item.NextKm != null ? item.NextKm - km : null;
                int? daysRemaining = item.Date != null ? item.Date.Value.DayNumber - today.DayNumber : null;

                if ((kmRemaining != null && kmRemaining <= 500) || (daysRemaining != null && daysRemaining <= 15))
                {
                    maintenance.Add(new MaintenanceAlertDTO
                    {
                        TruckId = truck.Id,
                        LicensePlate = truck.LicensePlate,
                        Kind = "scheduled",
                        Title = item.Activity,
                        Overdue = (kmRemaining != null && kmRemaining <= 0) || (daysRemaining != null && daysRemaining < 0),
                        KmRemaining = kmRemaining,
                        DaysRemaining = daysRemaining
                    });
                }
            }

            foreach (var tire in await _tireRepository.GetAllTruckTiresAsync())
            {
                if (!active.TryGetValue(tire.TruckId, out var truck))
                {
                    continue;
                }

                if (tire.Condition == "P" || (tire.TreadDepthMm != null && tire.TreadDepthMm < 1.6m))
                {
                    maintenance.Add(new MaintenanceAlertDTO
                    {
                        TruckId = truck.Id,
                        LicensePlate = truck.LicensePlate,
                        Kind = "tire",
                        Title = tire.Position,
                        Overdue = true
                    });
                }
            }

            return new AlertsDTO
            {
                Total = invoices.Count + payables.Count + documents.Count + maintenance.Count,
                Invoices = invoices,
                Payables = payables,
                Documents = documents,
                Maintenance = maintenance
            };
        }
    }
}
