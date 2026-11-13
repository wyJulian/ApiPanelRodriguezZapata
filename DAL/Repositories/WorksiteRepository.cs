using Domain.Worksites;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class WorksiteRepository : IWorksiteRepository
    {
        private readonly ApplicationDbContext _context;

        public WorksiteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Worksite>> GetAllWorksitesAsync(int? clientId)
        {
            var query = _context.Worksite.AsNoTracking();
            if (clientId.HasValue) query = query.Where(x => x.ClientId == clientId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Worksite?> GetWorksiteByIdAsync(int id) => await _context.Worksite.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Worksite> AddWorksiteAsync(Worksite entity)
        {
            var result = await _context.Worksite.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Worksite> UpdateWorksiteAsync(Worksite entity)
        {
            _context.Worksite.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteWorksiteAsync(int id)
        {
            var entity = await GetWorksiteByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Worksite.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountByClientIdAsync(int id) => await _context.Worksite.CountAsync(x => x.ClientId == id);
    }
}
