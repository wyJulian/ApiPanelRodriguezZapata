namespace Domain.MonthlyOperations
{
    public interface IMonthlyOperationRepository
    {
        Task<List<MonthlyOperation>> GetAllMonthlyOperationsAsync(int? truckId = null);
        Task<MonthlyOperation?> GetMonthlyOperationByIdAsync(int id);
        Task<MonthlyOperation> AddMonthlyOperationAsync(MonthlyOperation entity);
        Task<MonthlyOperation> UpdateMonthlyOperationAsync(MonthlyOperation entity);
        Task<bool> DeleteMonthlyOperationAsync(int id);
        Task<bool> ExistsByTruckIdAndMonthAsync(int truckId, DateOnly month, int? exceptId = null);
        Task<int> CountByTruckIdAsync(int id);
    }
}
