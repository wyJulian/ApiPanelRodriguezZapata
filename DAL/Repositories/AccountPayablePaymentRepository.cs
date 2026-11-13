using Domain.AccountPayablePayments;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class AccountPayablePaymentRepository : IAccountPayablePaymentRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountPayablePaymentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AccountPayablePayment>> GetAllAccountPayablePaymentsAsync(int? accountPayableId, int? expenseId)
        {
            var query = _context.AccountPayablePayment.AsNoTracking();
            if (accountPayableId.HasValue) query = query.Where(x => x.AccountPayableId == accountPayableId.Value);
            if (expenseId.HasValue) query = query.Where(x => x.ExpenseId == expenseId.Value);
            return await query.OrderBy(x => x.Date).ThenBy(x => x.Id).ToListAsync();
        }

        public async Task<AccountPayablePayment> AddAccountPayablePaymentAsync(AccountPayablePayment entity)
        {
            var result = await _context.AccountPayablePayment.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<decimal> SumByAccountPayableIdAsync(int id) => await _context.AccountPayablePayment.Where(x => x.AccountPayableId == id).SumAsync(x => (decimal?)x.Amount) ?? 0m;

        public async Task<int> DeleteByAccountPayableIdAsync(int id) => await _context.AccountPayablePayment.Where(x => x.AccountPayableId == id).ExecuteDeleteAsync();

        public async Task<int> DeleteByExpenseIdAsync(int id) => await _context.AccountPayablePayment.Where(x => x.ExpenseId == id).ExecuteDeleteAsync();
    }
}
