using Domain.Trips;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TripRepository : ITripRepository
    {
        private readonly ApplicationDbContext _context;

        public TripRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Trip>> GetAllTripsAsync(int? truckId, int? clientId, int? worksiteId, int? billingStatementId, int? invoiceId)
        {
            var query = _context.Trip.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            if (clientId.HasValue) query = query.Where(x => x.ClientId == clientId.Value);
            if (worksiteId.HasValue) query = query.Where(x => x.WorksiteId == worksiteId.Value);
            if (billingStatementId.HasValue) query = query.Where(x => x.BillingStatementId == billingStatementId.Value);
            if (invoiceId.HasValue) query = query.Where(x => x.InvoiceId == invoiceId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Trip?> GetTripByIdAsync(int id) => await _context.Trip.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Trip> AddTripAsync(Trip entity)
        {
            var result = await _context.Trip.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Trip> UpdateTripAsync(Trip entity)
        {
            _context.Trip.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteTripAsync(int id)
        {
            var entity = await GetTripByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Trip.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountByTruckIdAsync(int id) => await _context.Trip.CountAsync(x => x.TruckId == id);

        public async Task<int> CountByClientIdAsync(int id) => await _context.Trip.CountAsync(x => x.ClientId == id);

        public async Task<int> CountByWorksiteIdAsync(int id) => await _context.Trip.CountAsync(x => x.WorksiteId == id);

        public async Task<int> CountByWorksiteIdAndMaterialAsync(int worksiteId, string material) => await _context.Trip.CountAsync(x => x.WorksiteId == worksiteId && x.Material == material);

        public async Task<int> DeleteByBillingStatementIdAsync(int id) => await _context.Trip.Where(x => x.BillingStatementId == id).ExecuteDeleteAsync();

        public async Task<int> ClearByInvoiceIdAsync(int id) => await _context.Trip.Where(x => x.InvoiceId == id).ExecuteUpdateAsync(s => s.SetProperty(x => x.InvoiceId, (int?)null));
    }
}
