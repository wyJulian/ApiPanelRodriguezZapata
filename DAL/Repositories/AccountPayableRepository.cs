using Domain.AccountsPayable;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class AccountPayableRepository : IAccountPayableRepository
    {
        private readonly ApplicationDbContext _context;

        public AccountPayableRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AccountPayable>> GetAllAccountPayablesAsync(int? truckId, int? expenseId, int? worksiteId)
        {
            var query = _context.AccountPayable.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            if (expenseId.HasValue) query = query.Where(x => x.ExpenseId == expenseId.Value);
            if (worksiteId.HasValue) query = query.Where(x => x.WorksiteId == worksiteId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<AccountPayable?> GetAccountPayableByIdAsync(int id) => await _context.AccountPayable.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<AccountPayable> AddAccountPayableAsync(AccountPayable entity)
        {
            var result = await _context.AccountPayable.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<AccountPayable> UpdateAccountPayableAsync(AccountPayable entity)
        {
            _context.AccountPayable.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAccountPayableAsync(int id)
        {
            var entity = await GetAccountPayableByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.AccountPayable.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountByTruckIdAsync(int id) => await _context.AccountPayable.CountAsync(x => x.TruckId == id);

        public async Task<int> ClearByExpenseIdAsync(int id) => await _context.AccountPayable.Where(x => x.ExpenseId == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.ExpenseId, (int?)null));

        public async Task<int> CountByWorksiteIdAsync(int id) => await _context.AccountPayable.CountAsync(x => x.WorksiteId == id);
    }
}
