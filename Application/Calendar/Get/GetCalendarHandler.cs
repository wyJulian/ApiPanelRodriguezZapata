using Domain.AccountsPayable;
using Domain.Clients;
using Domain.DocumentExpirations;
using Domain.Reports;
using Domain.Trucks;
using FluentValidation;
using MediatR;
using System.Globalization;

namespace Application.Calendar.Get
{
    public class GetCalendarHandler : IRequestHandler<GetCalendarQuery, CalendarDTO>
    {
        private readonly IReportRepository _reportRepository;
        private readonly IDocumentExpirationRepository _documentRepository;
        private readonly IAccountPayableRepository _accountPayableRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IValidator<GetCalendarQuery> _validator;

        public GetCalendarHandler(IReportRepository reportRepository, IDocumentExpirationRepository documentRepository, IAccountPayableRepository accountPayableRepository, ITruckRepository truckRepository, IClientRepository clientRepository, IValidator<GetCalendarQuery> validator)
        {
            _reportRepository = reportRepository;
            _documentRepository = documentRepository;
            _accountPayableRepository = accountPayableRepository;
            _truckRepository = truckRepository;
            _clientRepository = clientRepository;
            _validator = validator;
        }

        public async Task<CalendarDTO> Handle(GetCalendarQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Bogota")));
            var month = string.IsNullOrWhiteSpace(request.Month) ? new DateOnly(today.Year, today.Month, 1) : DateOnly.ParseExact(request.Month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var next = month.AddMonths(1);
            var horizon = today.AddDays(60);

            var plates = (await _truckRepository.GetAllTrucksAsync()).ToDictionary(x => x.Id, x => x.LicensePlate);
            var clientNames = (await _clientRepository.GetAllClientsAsync()).ToDictionary(x => x.Id, x => x.Name);
            var documents = await _documentRepository.GetAllDocumentExpirationsAsync();
            var invoices = await _reportRepository.GetInvoiceBalancesAsync();
            var payables = await _accountPayableRepository.GetAllAccountPayablesAsync();

            var all = new List<CalendarEventDTO>();
            all.AddRange(documents.Select(x => new CalendarEventDTO
            {
                Date = x.ExpirationDate,
                Type = "document",
                Title = (plates.GetValueOrDefault(x.TruckId) ?? "") + " · " + x.Document,
                Paid = false
            }));
            all.AddRange(invoices.Select(x => new CalendarEventDTO
            {
                Date = x.IssueDate.AddDays(30),
                Type = "invoice",
                Title = x.Number + " · " + (clientNames.GetValueOrDefault(x.ClientId) ?? ""),
                Amount = x.Amount,
                Paid = x.Status == "paid"
            }));
            all.AddRange(payables.Select(x => new CalendarEventDTO
            {
                Date = x.Date.AddDays(x.TermDays ?? 0),
                Type = "payable",
                Title = x.Supplier + (string.IsNullOrWhiteSpace(x.SupplierInvoice) ? "" : " · " + x.SupplierInvoice),
                Amount = x.Amount,
                Paid = x.Status == "paid"
            }));

            return new CalendarDTO
            {
                Month = month.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                Events = all.Where(x => x.Date >= month && x.Date < next).OrderBy(x => x.Date).ToList(),
                Upcoming = all
                    .Where(x => !x.Paid && x.Date >= today && x.Date <= horizon)
                    .OrderBy(x => x.Date)
                    .Select(x => new CalendarUpcomingDTO { Date = x.Date, Type = x.Type, Title = x.Title, Amount = x.Amount, DaysLeft = x.Date.DayNumber - today.DayNumber })
                    .ToList()
            };
        }
    }
}
