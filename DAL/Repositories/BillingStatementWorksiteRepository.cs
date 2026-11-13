using Domain.BillingStatements;
using Microsoft.EntityFrameworkCore;
using Domain.BillingStatementWorksites;

namespace DAL.Repositories
{
    public class BillingStatementWorksiteRepository : IBillingStatementWorksiteRepository
    {
        private readonly ApplicationDbContext _context;

        public BillingStatementWorksiteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BillingStatementWorksite>> GetAllBillingStatementWorksitesAsync(int? billingStatementId, int? worksiteId)
        {
            var query = _context.BillingStatementWorksite.AsNoTracking();
            if (billingStatementId.HasValue) query = query.Where(x => x.BillingStatementId == billingStatementId.Value);
            if (worksiteId.HasValue) query = query.Where(x => x.WorksiteId == worksiteId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<BillingStatementWorksite?> GetBillingStatementWorksiteByIdAsync(int id) => await _context.BillingStatementWorksite.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<BillingStatementWorksite> AddBillingStatementWorksiteAsync(BillingStatementWorksite entity)
        {
            var result = await _context.BillingStatementWorksite.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<BillingStatementWorksite> UpdateBillingStatementWorksiteAsync(BillingStatementWorksite entity)
        {
            _context.BillingStatementWorksite.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteBillingStatementWorksiteAsync(int id)
        {
            var entity = await GetBillingStatementWorksiteByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.BillingStatementWorksite.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> DeleteByBillingStatementIdAsync(int id) => await _context.BillingStatementWorksite.Where(x => x.BillingStatementId == id).ExecuteDeleteAsync();

        public async Task<int> CountByWorksiteIdAsync(int id) => await _context.BillingStatementWorksite.CountAsync(x => x.WorksiteId == id);
    }
}
