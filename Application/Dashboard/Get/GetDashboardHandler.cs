using Domain.AccountPayablePayments;
using Domain.AccountsPayable;
using Domain.Clients;
using Domain.Reports;
using Domain.Trucks;
using FluentValidation;
using MediatR;
using System.Globalization;

namespace Application.Dashboard.Get
{
    public class GetDashboardHandler : IRequestHandler<GetDashboardQuery, DashboardDTO>
    {
        private readonly IReportRepository _reportRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IAccountPayableRepository _accountPayableRepository;
        private readonly IAccountPayablePaymentRepository _paymentRepository;
        private readonly IValidator<GetDashboardQuery> _validator;

        public GetDashboardHandler(IReportRepository reportRepository, ITruckRepository truckRepository, IClientRepository clientRepository, IAccountPayableRepository accountPayableRepository, IAccountPayablePaymentRepository paymentRepository, IValidator<GetDashboardQuery> validator)
        {
            _paymentRepository = paymentRepository;
            _reportRepository = reportRepository;
            _truckRepository = truckRepository;
            _clientRepository = clientRepository;
            _accountPayableRepository = accountPayableRepository;
            _validator = validator;
        }

        public async Task<DashboardDTO> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Bogota")));
            var month = string.IsNullOrWhiteSpace(request.Month) ? new DateOnly(today.Year, today.Month, 1) : DateOnly.ParseExact(request.Month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var next = month.AddMonths(1);
            var previous = month.AddMonths(-1);
            var firstMonth = month.AddMonths(-5);

            var income = await _reportRepository.GetTripTotalsByMonthAsync(firstMonth, next);
            var expense = await _reportRepository.GetExpenseTotalsByMonthAsync(firstMonth, next);
            decimal IncomeOf(DateOnly m) => income.Where(x => x.Year == m.Year && x.Month == m.Month).Sum(x => x.Amount);
            decimal ExpenseOf(DateOnly m) => expense.Where(x => x.Year == m.Year && x.Month == m.Month).Sum(x => x.Amount);

            var trucks = (await _truckRepository.GetAllTrucksAsync()).Where(x => x.IsActive).OrderBy(x => x.LicensePlate).ToList();
            var tripsByTruck = await _reportRepository.GetTripTotalsByTruckAsync(month, next);
            var expensesByTruck = await _reportRepository.GetExpenseTotalsByTruckAsync(month, next);

            var yearStart = new DateOnly(month.Year, 1, 1);
            var byClient = await _reportRepository.GetTripTotalsByClientAsync(yearStart, yearStart.AddYears(1));
            var clientNames = (await _clientRepository.GetAllClientsAsync()).ToDictionary(x => x.Id, x => x.Name);

            var pending = (await _reportRepository.GetInvoiceBalancesAsync()).Where(x => x.Status != "paid").ToList();
            var payables = (await _accountPayableRepository.GetAllAccountPayablesAsync()).Where(x => x.Status != "paid").ToList();
            var paidByPayable = (await _paymentRepository.GetAllAccountPayablePaymentsAsync())
                .GroupBy(p => p.AccountPayableId)
                .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount));

            var currentIncome = IncomeOf(month);
            var currentExpense = ExpenseOf(month);

            return new DashboardDTO
            {
                Month = month.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                Year = month.Year,
                Income = currentIncome,
                Expense = currentExpense,
                Profit = currentIncome - currentExpense,
                PreviousIncome = IncomeOf(previous),
                PreviousExpense = ExpenseOf(previous),
                PreviousProfit = IncomeOf(previous) - ExpenseOf(previous),
                TripCount = income.Where(x => x.Year == month.Year && x.Month == month.Month).Sum(x => x.Count),
                ReceivableTotal = pending.Sum(x => Math.Max(0, x.Amount - x.PaidAmount)),
                ReceivableInvoiceCount = pending.Count,
                OverdueInvoiceCount = pending.Count(x => x.IssueDate.AddDays(30) < today),
                PayableTotal = payables.Sum(x => x.Amount - paidByPayable.GetValueOrDefault(x.Id)),
                PayableCount = payables.Count,
                LastMonths = Enumerable.Range(0, 6).Select(i => firstMonth.AddMonths(i)).Select(m => new MonthSummaryDTO
                {
                    Month = m.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                    Income = IncomeOf(m),
                    Expense = ExpenseOf(m)
                }).ToList(),
                Trucks = trucks.Select(t =>
                {
                    var truckIncome = tripsByTruck.Where(x => x.TruckId == t.Id).Sum(x => x.Amount);
                    var truckExpense = expensesByTruck.Where(x => x.TruckId == t.Id).Sum(x => x.Amount);
                    return new TruckSummaryDTO { TruckId = t.Id, LicensePlate = t.LicensePlate, Income = truckIncome, Expense = truckExpense, Profit = truckIncome - truckExpense };
                }).ToList(),
                TopClients = byClient.OrderByDescending(x => x.Amount).Take(5).Select(x => new ClientTotalDTO
                {
                    ClientId = x.ClientId,
                    Name = clientNames.GetValueOrDefault(x.ClientId) ?? "",
                    Total = x.Amount
                }).ToList()
            };
        }
    }
}
