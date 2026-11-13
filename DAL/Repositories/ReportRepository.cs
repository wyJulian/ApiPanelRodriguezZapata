using Domain.Reports;
using Microsoft.EntityFrameworkCore;
using Domain.InvoicePayments;
using Domain.Invoices;

namespace DAL.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly ApplicationDbContext _context;

        public ReportRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AmountByMonth>> GetTripTotalsByMonthAsync(DateOnly from, DateOnly to) =>
            await _context.Trip.AsNoTracking()
                .Where(x => x.Date >= from && x.Date < to)
                .GroupBy(x => new { x.Date.Year, x.Date.Month })
                .Select(g => new AmountByMonth { Year = g.Key.Year, Month = g.Key.Month, Amount = g.Sum(x => x.Total), Count = g.Count() })
                .ToListAsync();

        public async Task<List<AmountByMonth>> GetExpenseTotalsByMonthAsync(DateOnly from, DateOnly to) =>
            await _context.Expense.AsNoTracking()
                .Where(x => x.Date >= from && x.Date < to)
                .GroupBy(x => new { x.Date.Year, x.Date.Month })
                .Select(g => new AmountByMonth { Year = g.Key.Year, Month = g.Key.Month, Amount = g.Sum(x => x.Amount), Count = g.Count() })
                .ToListAsync();

        public async Task<List<AmountByMonth>> GetCollectedByMonthAsync(DateOnly from, DateOnly to)
        {
            var payments = await _context.InvoicePayment.AsNoTracking()
                .Where(x => x.Date >= from && x.Date < to)
                .GroupBy(x => new { x.Date.Year, x.Date.Month })
                .Select(g => new AmountByMonth { Year = g.Key.Year, Month = g.Key.Month, Amount = g.Sum(x => x.Amount), Count = g.Count() })
                .ToListAsync();

            var withoutPayments = await _context.Invoice.AsNoTracking()
                .Where(i => i.Status == "paid" && i.PaidDate != null && i.PaidDate >= from && i.PaidDate < to && !_context.InvoicePayment.Any(p => p.InvoiceId == i.Id))
                .GroupBy(i => new { i.PaidDate!.Value.Year, i.PaidDate!.Value.Month })
                .Select(g => new AmountByMonth { Year = g.Key.Year, Month = g.Key.Month, Amount = g.Sum(i => i.Amount), Count = g.Count() })
                .ToListAsync();

            return payments.Concat(withoutPayments)
                .GroupBy(x => new { x.Year, x.Month })
                .Select(g => new AmountByMonth { Year = g.Key.Year, Month = g.Key.Month, Amount = g.Sum(x => x.Amount), Count = g.Sum(x => x.Count) })
                .ToList();
        }

        public async Task<List<AmountByTruck>> GetTripTotalsByTruckAsync(DateOnly from, DateOnly to) =>
            await _context.Trip.AsNoTracking()
                .Where(x => x.Date >= from && x.Date < to)
                .GroupBy(x => x.TruckId)
                .Select(g => new AmountByTruck { TruckId = g.Key, Amount = g.Sum(x => x.Total), Count = g.Count(), Volume = g.Sum(x => x.VolumeM3) })
                .ToListAsync();

        public async Task<List<AmountByTruck>> GetExpenseTotalsByTruckAsync(DateOnly from, DateOnly to) =>
            await _context.Expense.AsNoTracking()
                .Where(x => x.Date >= from && x.Date < to)
                .GroupBy(x => x.TruckId)
                .Select(g => new AmountByTruck { TruckId = g.Key, Amount = g.Sum(x => x.Amount), Count = g.Count() })
                .ToListAsync();

        public async Task<List<AmountByClient>> GetTripTotalsByClientAsync(DateOnly from, DateOnly to) =>
            await _context.Trip.AsNoTracking()
                .Where(x => x.Date >= from && x.Date < to)
                .GroupBy(x => x.ClientId)
                .Select(g => new AmountByClient { ClientId = g.Key, Amount = g.Sum(x => x.Total) })
                .ToListAsync();

        public async Task<List<ExpenseByCategory>> GetExpenseTotalsByCategoryAsync(DateOnly from, DateOnly to) =>
            await _context.Expense.AsNoTracking()
                .Where(x => x.Date >= from && x.Date < to)
                .GroupBy(x => new { x.Category, x.TruckId })
                .Select(g => new ExpenseByCategory { Category = g.Key.Category, TruckId = g.Key.TruckId, Amount = g.Sum(x => x.Amount) })
                .ToListAsync();

        public async Task<List<TruckKm>> GetKmByTruckAsync(DateOnly from, DateOnly to) =>
            await _context.MonthlyOperation.AsNoTracking()
                .Where(x => x.Month >= from && x.Month < to && x.StartKm != null && x.EndKm != null)
                .GroupBy(x => x.TruckId)
                .Select(g => new TruckKm { TruckId = g.Key, Km = g.Sum(x => x.EndKm!.Value - x.StartKm!.Value) })
                .ToListAsync();

        public async Task<UnbilledTrips> GetUnbilledTripsAsync() =>
            await _context.Trip.AsNoTracking()
                .Where(x => x.InvoiceId == null)
                .GroupBy(x => 1)
                .Select(g => new UnbilledTrips { Count = g.Count(), Amount = g.Sum(x => x.Total), WithoutStatementCount = g.Count(x => x.BillingStatementId == null) })
                .FirstOrDefaultAsync() ?? new UnbilledTrips();

        public async Task<List<InvoiceBalance>> GetInvoiceBalancesAsync()
        {
            var rows = await _context.Invoice.AsNoTracking()
                .Select(i => new
                {
                    i.Id,
                    i.Number,
                    i.ClientId,
                    i.IssueDate,
                    i.Amount,
                    i.Status,
                    i.PaidDate,
                    HasPdf = i.PdfPath != null,
                    i.PdfName,
                    PaymentCount = _context.InvoicePayment.Count(p => p.InvoiceId == i.Id),
                    PaymentsTotal = _context.InvoicePayment.Where(p => p.InvoiceId == i.Id).Sum(p => (decimal?)p.Amount) ?? 0
                })
                .ToListAsync();

            return rows.Select(i => new InvoiceBalance
            {
                Id = i.Id,
                Number = i.Number,
                ClientId = i.ClientId,
                IssueDate = i.IssueDate,
                Amount = i.Amount,
                Status = i.Status,
                PaidDate = i.PaidDate,
                HasPdf = i.HasPdf,
                PdfName = i.PdfName,
                PaymentCount = i.PaymentCount,
                PaidAmount = i.PaymentCount > 0 ? i.PaymentsTotal : (i.Status == "paid" ? i.Amount : 0)
            }).ToList();
        }
    }
}
