using Domain.Invoices;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> GetAllInvoicesAsync(int? clientId)
        {
            var query = _context.Invoice.AsNoTracking();
            if (clientId.HasValue) query = query.Where(x => x.ClientId == clientId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Invoice?> GetInvoiceByIdAsync(int id) => await _context.Invoice.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Invoice> AddInvoiceAsync(Invoice entity)
        {
            var result = await _context.Invoice.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Invoice> UpdateInvoiceAsync(Invoice entity)
        {
            _context.Invoice.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteInvoiceAsync(int id)
        {
            var entity = await GetInvoiceByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Invoice.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByNumberAsync(string value, int? exceptId = null) =>
            await _context.Invoice.AnyAsync(x => x.Number == value && (exceptId == null || x.Id != exceptId));

        public async Task<int> CountByClientIdAsync(int id) => await _context.Invoice.CountAsync(x => x.ClientId == id);
    }
}
