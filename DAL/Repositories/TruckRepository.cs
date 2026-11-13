using Domain.Trucks;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TruckRepository : ITruckRepository
    {
        private readonly ApplicationDbContext _context;

        public TruckRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Truck>> GetAllTrucksAsync()
        {
            var query = _context.Truck.AsNoTracking();

            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Truck?> GetTruckByIdAsync(int id) => await _context.Truck.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Truck> AddTruckAsync(Truck entity)
        {
            var result = await _context.Truck.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Truck> UpdateTruckAsync(Truck entity)
        {
            _context.Truck.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteTruckAsync(int id)
        {
            var entity = await GetTruckByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Truck.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByLicensePlateAsync(string value, int? exceptId = null) =>
            await _context.Truck.AnyAsync(x => x.LicensePlate == value && (exceptId == null || x.Id != exceptId));
    }
}
