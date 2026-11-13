namespace Domain.TruckScheduledMaintenances
{
    public interface ITruckScheduledMaintenanceRepository
    {
        Task<List<TruckScheduledMaintenance>> GetAllTruckScheduledMaintenancesAsync(int? truckId = null);
        Task<TruckScheduledMaintenance?> GetTruckScheduledMaintenanceByIdAsync(int id);
        Task<TruckScheduledMaintenance> AddTruckScheduledMaintenanceAsync(TruckScheduledMaintenance entity);
        Task<TruckScheduledMaintenance> UpdateTruckScheduledMaintenanceAsync(TruckScheduledMaintenance entity);
        Task<bool> DeleteTruckScheduledMaintenanceAsync(int id);
        Task<int> DeleteByTruckIdAsync(int id);
    }
}
