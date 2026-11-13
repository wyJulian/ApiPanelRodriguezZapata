using Domain.MonthlyOperations;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class MonthlyOperationRepository : IMonthlyOperationRepository
    {
        private readonly ApplicationDbContext _context;

        public MonthlyOperationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<MonthlyOperation>> GetAllMonthlyOperationsAsync(int? truckId)
        {
            var query = _context.MonthlyOperation.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<MonthlyOperation?> GetMonthlyOperationByIdAsync(int id) => await _context.MonthlyOperation.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<MonthlyOperation> AddMonthlyOperationAsync(MonthlyOperation entity)
        {
            var result = await _context.MonthlyOperation.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<MonthlyOperation> UpdateMonthlyOperationAsync(MonthlyOperation entity)
        {
            _context.MonthlyOperation.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteMonthlyOperationAsync(int id)
        {
            var entity = await GetMonthlyOperationByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.MonthlyOperation.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByTruckIdAndMonthAsync(int truckId, DateOnly month, int? exceptId = null) =>
            await _context.MonthlyOperation.AnyAsync(x => x.TruckId == truckId && x.Month == month && (exceptId == null || x.Id != exceptId));

        public async Task<int> CountByTruckIdAsync(int id) => await _context.MonthlyOperation.CountAsync(x => x.TruckId == id);
    }
}
