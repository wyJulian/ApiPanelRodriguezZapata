using Domain.DocumentExpirations;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class DocumentExpirationRepository : IDocumentExpirationRepository
    {
        private readonly ApplicationDbContext _context;

        public DocumentExpirationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DocumentExpiration>> GetAllDocumentExpirationsAsync(int? truckId)
        {
            var query = _context.DocumentExpiration.AsNoTracking();
            if (truckId.HasValue) query = query.Where(x => x.TruckId == truckId.Value);
            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<DocumentExpiration?> GetDocumentExpirationByIdAsync(int id) => await _context.DocumentExpiration.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<DocumentExpiration> AddDocumentExpirationAsync(DocumentExpiration entity)
        {
            var result = await _context.DocumentExpiration.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<DocumentExpiration> UpdateDocumentExpirationAsync(DocumentExpiration entity)
        {
            _context.DocumentExpiration.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteDocumentExpirationAsync(int id)
        {
            var entity = await GetDocumentExpirationByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.DocumentExpiration.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CountByTruckIdAsync(int id) => await _context.DocumentExpiration.CountAsync(x => x.TruckId == id);
    }
}
