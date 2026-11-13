namespace Domain.Incidents
{
    public interface IIncidentRepository
    {
        Task<List<Incident>> GetAllIncidentsAsync(int? truckId = null);
        Task<Incident?> GetIncidentByIdAsync(int id);
        Task<Incident> AddIncidentAsync(Incident entity);
        Task<Incident> UpdateIncidentAsync(Incident entity);
        Task<bool> DeleteIncidentAsync(int id);
        Task<int> CountByTruckIdAsync(int id);
    }
}
