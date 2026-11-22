using Domain.Materials;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class MaterialRepository : IMaterialRepository
    {
        private readonly ApplicationDbContext _context;

        public MaterialRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Material>> GetAllMaterialsAsync(int? worksiteId)
        {
            var query = _context.Material.AsNoTracking();
            if (worksiteId.HasValue) query = query.Where(x => x.WorksiteId == worksiteId.Value);
            return await query.OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<Material?> GetMaterialByIdAsync(int id) => await _context.Material.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Material> AddMaterialAsync(Material entity)
        {
            var result = await _context.Material.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Material> UpdateMaterialAsync(Material entity)
        {
            _context.Material.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteMaterialAsync(int id)
        {
            var entity = await GetMaterialByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Material.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByWorksiteIdAndNameAsync(int worksiteId, string name, int? exceptId = null) =>
            await _context.Material.AnyAsync(x => x.WorksiteId == worksiteId && x.Name == name && (exceptId == null || x.Id != exceptId));

        public async Task<int> DeleteByWorksiteIdAsync(int id) => await _context.Material.Where(x => x.WorksiteId == id).ExecuteDeleteAsync();
    }
}
