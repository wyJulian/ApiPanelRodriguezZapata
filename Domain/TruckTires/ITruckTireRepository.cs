namespace Domain.TruckTires
{
    public interface ITruckTireRepository
    {
        Task<List<TruckTire>> GetAllTruckTiresAsync(int? truckId = null);
        Task<TruckTire?> GetTruckTireByIdAsync(int id);
        Task<TruckTire> AddTruckTireAsync(TruckTire entity);
        Task<TruckTire> UpdateTruckTireAsync(TruckTire entity);
        Task<bool> DeleteTruckTireAsync(int id);
        Task<int> DeleteByTruckIdAsync(int id);
    }
}
