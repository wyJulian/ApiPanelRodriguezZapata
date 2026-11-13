namespace Domain.Maintenances
{
    public interface IMaintenanceRepository
    {
        Task<List<Maintenance>> GetAllMaintenancesAsync(int? truckId = null, int? expenseId = null);
        Task<Maintenance?> GetMaintenanceByIdAsync(int id);
        Task<Maintenance> AddMaintenanceAsync(Maintenance entity);
        Task<Maintenance> UpdateMaintenanceAsync(Maintenance entity);
        Task<bool> DeleteMaintenanceAsync(int id);
        Task<int> CountByTruckIdAsync(int id);
        Task<int> ClearByExpenseIdAsync(int id);
    }
}
