using Domain.BillingStatements;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class BillingStatementRepository : IBillingStatementRepository
    {
        private readonly ApplicationDbContext _context;

        public BillingStatementRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BillingStatement>> GetAllBillingStatementsAsync(int? clientId, int? invoiceId)
        {
            var query = _context.BillingStatement.AsNoTracking();
            if (clientId.HasValue) query = query.Where(x => x.ClientId == clientId.Value);
            if (invoiceId.HasValue) query = query.Where(x => x.InvoiceId == invoiceId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<BillingStatement?> GetBillingStatementByIdAsync(int id) => await _context.BillingStatement.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<BillingStatement> AddBillingStatementAsync(BillingStatement entity)
        {
            var result = await _context.BillingStatement.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<BillingStatement> UpdateBillingStatementAsync(BillingStatement entity)
        {
            _context.BillingStatement.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteBillingStatementAsync(int id)
        {
            var entity = await GetBillingStatementByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.BillingStatement.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByClientIdAndNumberAsync(int clientId, int number, int? exceptId = null) =>
            await _context.BillingStatement.AnyAsync(x => x.ClientId == clientId && x.Number == number && (exceptId == null || x.Id != exceptId));

        public async Task<int> CountByClientIdAsync(int id) => await _context.BillingStatement.CountAsync(x => x.ClientId == id);

        public async Task<int> ClearByInvoiceIdAsync(int id) => await _context.BillingStatement.Where(x => x.InvoiceId == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.InvoiceId, (int?)null));
    }
}
