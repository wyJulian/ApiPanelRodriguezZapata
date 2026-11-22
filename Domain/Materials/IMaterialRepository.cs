namespace Domain.Materials
{
    public interface IMaterialRepository
    {
        Task<List<Material>> GetAllMaterialsAsync(int? worksiteId = null);
        Task<Material?> GetMaterialByIdAsync(int id);
        Task<Material> AddMaterialAsync(Material entity);
        Task<Material> UpdateMaterialAsync(Material entity);
        Task<bool> DeleteMaterialAsync(int id);
        Task<bool> ExistsByWorksiteIdAndNameAsync(int worksiteId, string name, int? exceptId = null);
        Task<int> DeleteByWorksiteIdAsync(int id);
    }
}
