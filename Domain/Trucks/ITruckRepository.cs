namespace Domain.Trucks
{
    public interface ITruckRepository
    {
        Task<List<Truck>> GetAllTrucksAsync();
        Task<Truck?> GetTruckByIdAsync(int id);
        Task<Truck> AddTruckAsync(Truck entity);
        Task<Truck> UpdateTruckAsync(Truck entity);
        Task<bool> DeleteTruckAsync(int id);
        Task<bool> ExistsByLicensePlateAsync(string value, int? exceptId = null);
    }
}
