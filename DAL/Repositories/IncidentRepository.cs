using Domain.Incidents;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class IncidentRepository : IIncidentRepository
    {
        private readonly ApplicationDbContext _context;

        public IncidentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Incident>> GetAllIncidentsAsync(int? truckId)
        {
            var query = _context.Incident.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Incident?> GetIncidentByIdAsync(int id) => await _context.Incident.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Incident> AddIncidentAsync(Incident entity)
        {
            var result = await _context.Incident.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Incident> UpdateIncidentAsync(Incident entity)
        {
            _context.Incident.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteIncidentAsync(int id)
        {
            var entity = await GetIncidentByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Incident.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountByTruckIdAsync(int id) => await _context.Incident.CountAsync(x => x.TruckId == id);
    }
}
