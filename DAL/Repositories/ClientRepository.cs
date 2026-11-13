using Domain.Clients;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private readonly ApplicationDbContext _context;

        public ClientRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Client>> GetAllClientsAsync()
        {
            var query = _context.Client.AsNoTracking();

            return await query.OrderBy(x => x.Id).ToListAsync();
        }

        public async Task<Client?> GetClientByIdAsync(int id) => await _context.Client.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Client> AddClientAsync(Client entity)
        {
            var result = await _context.Client.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Client> UpdateClientAsync(Client entity)
        {
            _context.Client.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            var entity = await GetClientByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Client.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByNameAsync(string value, int? exceptId = null) =>
            await _context.Client.AnyAsync(x => x.Name == value && (exceptId == null || x.Id != exceptId));
    }
}
