namespace Domain.Reports
{
    public interface IReportRepository
    {
        Task<List<AmountByMonth>> GetTripTotalsByMonthAsync(DateOnly from, DateOnly to);
        Task<List<AmountByMonth>> GetExpenseTotalsByMonthAsync(DateOnly from, DateOnly to);
        Task<List<AmountByMonth>> GetCollectedByMonthAsync(DateOnly from, DateOnly to);
        Task<List<AmountByTruck>> GetTripTotalsByTruckAsync(DateOnly from, DateOnly to);
        Task<List<AmountByTruck>> GetExpenseTotalsByTruckAsync(DateOnly from, DateOnly to);
        Task<List<AmountByClient>> GetTripTotalsByClientAsync(DateOnly from, DateOnly to);
        Task<List<ExpenseByCategory>> GetExpenseTotalsByCategoryAsync(DateOnly from, DateOnly to);
        Task<List<TruckKm>> GetKmByTruckAsync(DateOnly from, DateOnly to);
        Task<UnbilledTrips> GetUnbilledTripsAsync();
        Task<List<InvoiceBalance>> GetInvoiceBalancesAsync();
    }
}
