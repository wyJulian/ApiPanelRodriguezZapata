using Domain.Roles;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public RoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Role>> GetAllRolesAsync() => await _context.Role.AsNoTracking().OrderBy(x => x.Name).ToListAsync();

        public async Task<Role?> GetRoleByIdAsync(int id) => await _context.Role.FirstOrDefaultAsync(x => x.Id == id);

        public async Task<Role> AddRoleAsync(Role entity)
        {
            var result = await _context.Role.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Role> UpdateRoleAsync(Role entity)
        {
            _context.Role.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteRoleAsync(int id)
        {
            var entity = await GetRoleByIdAsync(id);
            if (entity == null)
            {
                return false;
            }

            _context.Role.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsByNameAsync(string name, int? exceptId = null) =>
            await _context.Role.AnyAsync(x => x.Name == name && (exceptId == null || x.Id != exceptId));
    }
}
