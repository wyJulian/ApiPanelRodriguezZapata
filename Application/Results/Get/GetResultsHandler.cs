using Domain.Reports;
using Domain.Trucks;
using FluentValidation;
using MediatR;
using System.Globalization;

namespace Application.Results.Get
{
    public class GetResultsHandler : IRequestHandler<GetResultsQuery, ResultsDTO>
    {
        private readonly IReportRepository _reportRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly IValidator<GetResultsQuery> _validator;

        public GetResultsHandler(IReportRepository reportRepository, ITruckRepository truckRepository, IValidator<GetResultsQuery> validator)
        {
            _reportRepository = reportRepository;
            _truckRepository = truckRepository;
            _validator = validator;
        }

        public async Task<ResultsDTO> Handle(GetResultsQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var today = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("America/Bogota")));
            var period = string.IsNullOrWhiteSpace(request.Month) ? null : request.Month;
            var year = request.Year ?? (period != null ? int.Parse(period[..4]) : today.Year);
            var yearStart = new DateOnly(year, 1, 1);
            var yearEnd = yearStart.AddYears(1);
            var currentMonth = new DateOnly(today.Year, today.Month, 1);

            var income = await _reportRepository.GetTripTotalsByMonthAsync(yearStart.AddMonths(-1), yearEnd);
            var expense = await _reportRepository.GetExpenseTotalsByMonthAsync(yearStart.AddMonths(-1), yearEnd);
            var collected = await _reportRepository.GetCollectedByMonthAsync(yearStart, yearEnd);
            decimal IncomeOf(DateOnly m) => income.Where(x => x.Year == m.Year && x.Month == m.Month).Sum(x => x.Amount);
            decimal ExpenseOf(DateOnly m) => expense.Where(x => x.Year == m.Year && x.Month == m.Month).Sum(x => x.Amount);
            bool HasData(DateOnly m) => income.Any(x => x.Year == m.Year && x.Month == m.Month) || expense.Any(x => x.Year == m.Year && x.Month == m.Month);

            var allMonths = Enumerable.Range(0, 12).Select(i => yearStart.AddMonths(i)).ToList();
            var firstWithData = allMonths.Where(m => m.Year == year && HasData(m)).Cast<DateOnly?>().FirstOrDefault() ?? currentMonth;
            var months = allMonths.Where(m => m >= firstWithData && (m <= currentMonth || HasData(m))).ToList();

            var monthRows = months.Select(m => new ResultMonthDTO
            {
                Month = m.ToString("yyyy-MM", CultureInfo.InvariantCulture),
                TripCount = income.Where(x => x.Year == m.Year && x.Month == m.Month).Sum(x => x.Count),
                Income = IncomeOf(m),
                Expense = ExpenseOf(m),
                Profit = IncomeOf(m) - ExpenseOf(m),
                PreviousProfit = IncomeOf(m.AddMonths(-1)) - ExpenseOf(m.AddMonths(-1)),
                Collected = collected.Where(x => x.Year == m.Year && x.Month == m.Month).Sum(x => x.Amount)
            }).ToList();

            var from = period != null ? DateOnly.ParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture) : yearStart;
            var to = period != null ? from.AddMonths(1) : yearEnd;

            var tripsByTruck = await _reportRepository.GetTripTotalsByTruckAsync(from, to);
            var expensesByTruck = await _reportRepository.GetExpenseTotalsByTruckAsync(from, to);
            var kmByTruck = await _reportRepository.GetKmByTruckAsync(from, to);
            var categories = await _reportRepository.GetExpenseTotalsByCategoryAsync(from, to);
            var allTrucks = await _truckRepository.GetAllTrucksAsync();

            var trucks = allTrucks
                .Where(t => t.IsActive || tripsByTruck.Any(x => x.TruckId == t.Id) || expensesByTruck.Any(x => x.TruckId == t.Id))
                .OrderBy(t => t.LicensePlate)
                .Select(t =>
                {
                    var truckIncome = tripsByTruck.Where(x => x.TruckId == t.Id).Sum(x => x.Amount);
                    var truckExpense = expensesByTruck.Where(x => x.TruckId == t.Id).Sum(x => x.Amount);
                    return new ResultTruckDTO
                    {
                        TruckId = t.Id,
                        LicensePlate = t.LicensePlate,
                        IsActive = t.IsActive,
                        TripCount = tripsByTruck.Where(x => x.TruckId == t.Id).Sum(x => x.Count),
                        Volume = tripsByTruck.Where(x => x.TruckId == t.Id).Sum(x => x.Volume),
                        Income = truckIncome,
                        Expense = truckExpense,
                        Profit = truckIncome - truckExpense,
                        Km = kmByTruck.Where(x => x.TruckId == t.Id).Sum(x => x.Km)
                    };
                }).ToList();

            return new ResultsDTO
            {
                Year = year,
                Period = period,
                Months = monthRows,
                TotalIncome = monthRows.Sum(x => x.Income),
                TotalExpense = monthRows.Sum(x => x.Expense),
                TotalCollected = monthRows.Sum(x => x.Collected),
                TotalTrips = monthRows.Sum(x => x.TripCount),
                Trucks = trucks,
                GeneralExpense = expensesByTruck.Where(x => x.TruckId == null).Sum(x => x.Amount),
                Categories = categories.GroupBy(x => x.Category)
                    .Select(g => new ResultCategoryDTO
                    {
                        Category = g.Key,
                        Total = g.Sum(x => x.Amount),
                        Amounts = g.Select(x => new CategoryAmountDTO { TruckId = x.TruckId, Amount = x.Amount }).ToList()
                    })
                    .OrderByDescending(x => x.Total)
                    .ToList()
            };
        }
    }
}
