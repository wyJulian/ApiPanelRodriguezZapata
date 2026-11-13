using Domain.Maintenances;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class MaintenanceRepository : IMaintenanceRepository
    {
        private readonly ApplicationDbContext _context;

        public MaintenanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Maintenance>> GetAllMaintenancesAsync(int? truckId, int? expenseId)
        {
            var query = _context.Maintenance.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            if (expenseId.HasValue) query = query.Where(x => x.ExpenseId == expenseId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Maintenance?> GetMaintenanceByIdAsync(int id) => await _context.Maintenance.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Maintenance> AddMaintenanceAsync(Maintenance entity)
        {
            var result = await _context.Maintenance.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Maintenance> UpdateMaintenanceAsync(Maintenance entity)
        {
            _context.Maintenance.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteMaintenanceAsync(int id)
        {
            var entity = await GetMaintenanceByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Maintenance.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountByTruckIdAsync(int id) => await _context.Maintenance.CountAsync(x => x.TruckId == id);

        public async Task<int> ClearByExpenseIdAsync(int id) => await _context.Maintenance.Where(x => x.ExpenseId == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.ExpenseId, (int?)null));
    }
}
