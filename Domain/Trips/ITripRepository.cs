namespace Domain.Trips
{
    public interface ITripRepository
    {
        Task<List<Trip>> GetAllTripsAsync(int? truckId = null, int? clientId = null, int? worksiteId = null, int? billingStatementId = null, int? invoiceId = null);
        Task<Trip?> GetTripByIdAsync(int id);
        Task<Trip> AddTripAsync(Trip entity);
        Task<Trip> UpdateTripAsync(Trip entity);
        Task<bool> DeleteTripAsync(int id);
        Task<int> CountByTruckIdAsync(int id);
        Task<int> CountByClientIdAsync(int id);
        Task<int> CountByWorksiteIdAsync(int id);
        Task<int> CountByWorksiteIdAndMaterialAsync(int worksiteId, string material);
        Task<int> DeleteByBillingStatementIdAsync(int id);
        Task<int> ClearByInvoiceIdAsync(int id);
    }
}
