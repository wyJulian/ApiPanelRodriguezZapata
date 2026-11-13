using Domain.Pages;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class PageRepository : IPageRepository
    {
        private readonly ApplicationDbContext _context;

        public PageRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Page>> GetAllPagesAsync() => await _context.Page.AsNoTracking().OrderBy(x => x.Name).ToListAsync();

        public async Task<Page?> GetPageByIdAsync(int id) => await _context.Page.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Page> AddPageAsync(Page entity)
        {
            var result = await _context.Page.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Page> UpdatePageAsync(Page entity)
        {
            _context.Page.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeletePageAsync(int id)
        {
            var entity = await GetPageByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Page.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByRouteAsync(string route, int? exceptId = null) =>
            await _context.Page.AnyAsync(x => x.Route == route && (exceptId == null || x.Id != exceptId));
    }
}
