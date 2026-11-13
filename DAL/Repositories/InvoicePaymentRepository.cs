using Domain.Invoices;
using Microsoft.EntityFrameworkCore;
using Domain.InvoicePayments;

namespace DAL.Repositories
{
    public class InvoicePaymentRepository : IInvoicePaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoicePaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<InvoicePayment>> GetAllInvoicePaymentsAsync(int? invoiceId)
        {
            var query = _context.InvoicePayment.AsNoTracking();
            if (invoiceId.HasValue) query = query.Where(x => x.InvoiceId == invoiceId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<InvoicePayment?> GetInvoicePaymentByIdAsync(int id) => await _context.InvoicePayment.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<InvoicePayment> AddInvoicePaymentAsync(InvoicePayment entity)
        {
            var result = await _context.InvoicePayment.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<InvoicePayment> UpdateInvoicePaymentAsync(InvoicePayment entity)
        {
            _context.InvoicePayment.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteInvoicePaymentAsync(int id)
        {
            var entity = await GetInvoicePaymentByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.InvoicePayment.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> DeleteByInvoiceIdAsync(int id) => await _context.InvoicePayment.Where(x => x.InvoiceId == id).ExecuteDeleteAsync();
    }
}
