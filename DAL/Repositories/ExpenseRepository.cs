using Domain.Expenses;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpenseRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Expense>> GetAllExpensesAsync(int? truckId, int? worksiteId)
        {
            var query = _context.Expense.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            if (worksiteId.HasValue) query = query.Where(x => x.WorksiteId == worksiteId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Expense?> GetExpenseByIdAsync(int id) => await _context.Expense.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Expense> AddExpenseAsync(Expense entity)
        {
            var result = await _context.Expense.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Expense> UpdateExpenseAsync(Expense entity)
        {
            _context.Expense.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteExpenseAsync(int id)
        {
            var entity = await GetExpenseByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Expense.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountByTruckIdAsync(int id) => await _context.Expense.CountAsync(x => x.TruckId == id);

        public async Task<int> CountByWorksiteIdAsync(int id) => await _context.Expense.CountAsync(x => x.WorksiteId == id);
    }
}
