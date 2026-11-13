namespace Domain.Worksites
{
    public interface IWorksiteRepository
    {
        Task<List<Worksite>> GetAllWorksitesAsync(int? clientId = null);
        Task<Worksite?> GetWorksiteByIdAsync(int id);
        Task<Worksite> AddWorksiteAsync(Worksite entity);
        Task<Worksite> UpdateWorksiteAsync(Worksite entity);
        Task<bool> DeleteWorksiteAsync(int id);
        Task<int> CountByClientIdAsync(int id);
    }
}
