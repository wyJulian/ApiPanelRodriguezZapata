using Domain.Trucks;
using Microsoft.EntityFrameworkCore;
using Domain.TruckScheduledMaintenances;

namespace DAL.Repositories
{
    public class TruckScheduledMaintenanceRepository : ITruckScheduledMaintenanceRepository
    {
        private readonly ApplicationDbContext _context;

        public TruckScheduledMaintenanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TruckScheduledMaintenance>> GetAllTruckScheduledMaintenancesAsync(int? truckId)
        {
            var query = _context.TruckScheduledMaintenance.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<TruckScheduledMaintenance?> GetTruckScheduledMaintenanceByIdAsync(int id) => await _context.TruckScheduledMaintenance.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<TruckScheduledMaintenance> AddTruckScheduledMaintenanceAsync(TruckScheduledMaintenance entity)
        {
            var result = await _context.TruckScheduledMaintenance.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<TruckScheduledMaintenance> UpdateTruckScheduledMaintenanceAsync(TruckScheduledMaintenance entity)
        {
            _context.TruckScheduledMaintenance.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteTruckScheduledMaintenanceAsync(int id)
        {
            var entity = await GetTruckScheduledMaintenanceByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.TruckScheduledMaintenance.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> DeleteByTruckIdAsync(int id) => await _context.TruckScheduledMaintenance.Where(x => x.TruckId == id).ExecuteDeleteAsync();
    }
}
