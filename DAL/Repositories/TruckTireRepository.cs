using Domain.Trucks;
using Microsoft.EntityFrameworkCore;
using Domain.TruckTires;

namespace DAL.Repositories
{
    public class TruckTireRepository : ITruckTireRepository
    {
        private readonly ApplicationDbContext _context;

        public TruckTireRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TruckTire>> GetAllTruckTiresAsync(int? truckId)
        {
            var query = _context.TruckTire.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<TruckTire?> GetTruckTireByIdAsync(int id) => await _context.TruckTire.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<TruckTire> AddTruckTireAsync(TruckTire entity)
        {
            var result = await _context.TruckTire.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<TruckTire> UpdateTruckTireAsync(TruckTire entity)
        {
            _context.TruckTire.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteTruckTireAsync(int id)
        {
            var entity = await GetTruckTireByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.TruckTire.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> DeleteByTruckIdAsync(int id) => await _context.TruckTire.Where(x => x.TruckId == id).ExecuteDeleteAsync();
    }
}
