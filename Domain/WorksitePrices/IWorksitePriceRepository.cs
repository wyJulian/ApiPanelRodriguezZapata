namespace Domain.WorksitePrices
{
    public interface IWorksitePriceRepository
    {
        Task<List<WorksitePrice>> GetAllWorksitePricesAsync(int? worksiteId = null);
        Task<WorksitePrice?> GetWorksitePriceByIdAsync(int id);
        Task<WorksitePrice> AddWorksitePriceAsync(WorksitePrice entity);
        Task<WorksitePrice> UpdateWorksitePriceAsync(WorksitePrice entity);
        Task<bool> DeleteWorksitePriceAsync(int id);
        Task<bool> ExistsByWorksiteIdAndMaterialAsync(int worksiteId, string material, int? exceptId = null);
        Task<int> DeleteByWorksiteIdAsync(int id);
    }
}
