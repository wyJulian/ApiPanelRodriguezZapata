using Domain.Worksites;
using Microsoft.EntityFrameworkCore;
using Domain.WorksitePrices;

namespace DAL.Repositories
{
    public class WorksitePriceRepository : IWorksitePriceRepository
    {
        private readonly ApplicationDbContext _context;

        public WorksitePriceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<WorksitePrice>> GetAllWorksitePricesAsync(int? worksiteId)
        {
            var query = _context.WorksitePrice.AsNoTracking();
            if (worksiteId.HasValue) query = query.Where(x => x.WorksiteId == worksiteId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<WorksitePrice?> GetWorksitePriceByIdAsync(int id) => await _context.WorksitePrice.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<WorksitePrice> AddWorksitePriceAsync(WorksitePrice entity)
        {
            var result = await _context.WorksitePrice.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<WorksitePrice> UpdateWorksitePriceAsync(WorksitePrice entity)
        {
            _context.WorksitePrice.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteWorksitePriceAsync(int id)
        {
            var entity = await GetWorksitePriceByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.WorksitePrice.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByWorksiteIdAndMaterialAsync(int worksiteId, string material, int? exceptId = null) =>
            await _context.WorksitePrice.AnyAsync(x => x.WorksiteId == worksiteId && x.Material == material && (exceptId == null || x.Id != exceptId));

        public async Task<int> DeleteByWorksiteIdAsync(int id) => await _context.WorksitePrice.Where(x => x.WorksiteId == id).ExecuteDeleteAsync();
    }
}
