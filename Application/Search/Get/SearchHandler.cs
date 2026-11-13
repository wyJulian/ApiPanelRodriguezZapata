using Domain.AccountsPayable;
using Domain.BillingStatements;
using Domain.Clients;
using Domain.Expenses;
using Domain.Invoices;
using Domain.Reports;
using Domain.Trips;
using Domain.Trucks;
using Domain.UserRoles;
using Domain.Worksites;
using FluentValidation;
using MediatR;
using System.Globalization;
using System.Text;

namespace Application.Search.Get
{
    public class SearchHandler : IRequestHandler<SearchQuery, SearchDTO>
    {
        private const int PerGroup = 8;

        private readonly IClientRepository _clientRepository;
        private readonly IWorksiteRepository _worksiteRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementRepository _billingStatementRepository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IAccountPayableRepository _accountPayableRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IValidator<SearchQuery> _validator;

        public SearchHandler(IClientRepository clientRepository, IWorksiteRepository worksiteRepository, ITruckRepository truckRepository, ITripRepository tripRepository, IBillingStatementRepository billingStatementRepository, IInvoiceRepository invoiceRepository, IExpenseRepository expenseRepository, IAccountPayableRepository accountPayableRepository, IUserRoleRepository userRoleRepository, IValidator<SearchQuery> validator)
        {
            _userRoleRepository = userRoleRepository;
            _clientRepository = clientRepository;
            _worksiteRepository = worksiteRepository;
            _truckRepository = truckRepository;
            _tripRepository = tripRepository;
            _billingStatementRepository = billingStatementRepository;
            _invoiceRepository = invoiceRepository;
            _expenseRepository = expenseRepository;
            _accountPayableRepository = accountPayableRepository;
            _validator = validator;
        }

        private static string Normalize(string? value)
        {
            var decomposed = (value ?? "").Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder();
            foreach (var c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            return builder.ToString().ToLowerInvariant();
        }

        public async Task<SearchDTO> Handle(SearchQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var words = Normalize(request.Q).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
            {
                return new SearchDTO { Groups = new List<SearchGroupDTO>() };
            }

            var access = await _userRoleRepository.GetAccessByUserIdAsync(request.CurrentUserId);
            bool Allowed(string route) => access.IsAdmin || access.Routes.Contains(route);

            var clients = await _clientRepository.GetAllClientsAsync();
            var worksites = await _worksiteRepository.GetAllWorksitesAsync();
            var trucks = await _truckRepository.GetAllTrucksAsync();
            var clientNames = clients.ToDictionary(x => x.Id, x => x.Name);
            var worksiteNames = worksites.ToDictionary(x => x.Id, x => x.Name);
            var plates = trucks.ToDictionary(x => x.Id, x => x.LicensePlate);

            var groups = new List<SearchGroupDTO>();

            void Add<T>(string group, IEnumerable<T> source, Func<T, string?[]> fields, Func<T, SearchItemDTO> item)
            {
                var hits = source.Where(x =>
                {
                    var text = Normalize(string.Join(' ', fields(x)));
                    return words.All(w => text.Contains(w));
                }).ToList();

                if (hits.Count > 0)
                {
                    groups.Add(new SearchGroupDTO { Group = group, Total = hits.Count, Items = hits.Take(PerGroup).Select(item).ToList() });
                }
            }

            Add("clients", clients, x => new[] { x.Name, x.TaxId, x.Phone, x.Email }, x => new SearchItemDTO { Id = x.Id, Title = x.Name, Subtitle = x.TaxId });

            Add("worksites", worksites, x => new[] { x.Name, x.Location, x.Contact, x.Phone, clientNames.GetValueOrDefault(x.ClientId) },
                x => new SearchItemDTO { Id = x.Id, Title = x.Name, Subtitle = clientNames.GetValueOrDefault(x.ClientId) });

            Add("trucks", trucks, x => new[] { x.LicensePlate, x.Brand, x.Line, x.DriverName, x.Owner },
                x => new SearchItemDTO { Id = x.Id, Title = x.LicensePlate, Subtitle = string.Join(' ', new[] { x.Brand, x.Line }.Where(s => !string.IsNullOrWhiteSpace(s))) });

            var trips = (await _tripRepository.GetAllTripsAsync()).OrderByDescending(x => x.Date).ToList();
            Add("trips", trips, x => new[] { x.ReceiptNumber, x.DispatchNote, x.Material, plates.GetValueOrDefault(x.TruckId), clientNames.GetValueOrDefault(x.ClientId), x.WorksiteId == null ? null : worksiteNames.GetValueOrDefault(x.WorksiteId.Value), x.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) },
                x => new SearchItemDTO { Id = x.Id, Title = x.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " · " + plates.GetValueOrDefault(x.TruckId), Subtitle = x.Material + " · " + clientNames.GetValueOrDefault(x.ClientId) });

            var statements = await _billingStatementRepository.GetAllBillingStatementsAsync();
            Add("billingStatements", statements, x => new[] { x.Number.ToString(CultureInfo.InvariantCulture), clientNames.GetValueOrDefault(x.ClientId) },
                x => new SearchItemDTO { Id = x.Id, Title = x.Number.ToString(CultureInfo.InvariantCulture), Subtitle = clientNames.GetValueOrDefault(x.ClientId) });

            if (Allowed("cartera"))
            {
                var invoices = await _invoiceRepository.GetAllInvoicesAsync();
                Add("invoices", invoices, x => new[] { x.Number, clientNames.GetValueOrDefault(x.ClientId) },
                    x => new SearchItemDTO { Id = x.Id, Title = x.Number, Subtitle = clientNames.GetValueOrDefault(x.ClientId) });
            }

            if (Allowed("gastos"))
            {
                var expenses = (await _expenseRepository.GetAllExpensesAsync()).OrderByDescending(x => x.Date).ToList();
                Add("expenses", expenses, x => new[] { x.Category, x.Description, x.Supplier, x.TruckId == null ? null : plates.GetValueOrDefault(x.TruckId.Value) },
                    x => new SearchItemDTO { Id = x.Id, Title = x.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " · " + x.Category, Subtitle = x.Description ?? x.Supplier });
            }

            if (Allowed("por-pagar"))
            {
                var payables = await _accountPayableRepository.GetAllAccountPayablesAsync();
                Add("accountsPayable", payables, x => new[] { x.Supplier, x.SupplierInvoice, x.Description, x.Category },
                    x => new SearchItemDTO { Id = x.Id, Title = x.Supplier, Subtitle = x.SupplierInvoice });
            }

            return new SearchDTO { Groups = groups };
        }
    }
}
