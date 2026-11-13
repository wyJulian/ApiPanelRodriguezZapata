using Domain.UserRoles;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRoleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<UserRoleDTO>> GetAllUserRolesAsync(int? userId = null) =>
            await (from ur in _context.UserRole.AsNoTracking()
                   join r in _context.Role.AsNoTracking() on ur.RoleId equals r.Id
                   where userId == null || ur.UserId == userId
                   orderby r.Name
                   select new UserRoleDTO { UserId = ur.UserId, RoleId = r.Id, RoleName = r.Name, IsSystem = r.IsSystem }).ToListAsync();

        public async Task<UserRole> AddUserRoleAsync(UserRole entity)
        {
            var result = await _context.UserRole.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<int> DeleteByUserIdAsync(int id)
        {
            var items = await _context.UserRole.Where(x => x.UserId == id).ToListAsync();
            _context.UserRole.RemoveRange(items);
            await _context.SaveChangesAsync();
            return items.Count;
        }

        public async Task<int> CountByRoleIdAsync(int id) => await _context.UserRole.CountAsync(x => x.RoleId == id);

        public async Task<UserAccess> GetAccessByUserIdAsync(int userId)
        {
            var roles = await (from ur in _context.UserRole.AsNoTracking()
                               join r in _context.Role.AsNoTracking() on ur.RoleId equals r.Id
                               where ur.UserId == userId
                               select new { r.Id, r.IsSystem }).ToListAsync();

            if (roles.Any(x => x.IsSystem))
            {
                return new UserAccess { IsAdmin = true, Routes = await _context.Page.AsNoTracking().Select(x => x.Route).ToListAsync() };
            }

            var roleIds = roles.Select(x => x.Id).ToList();
            var routes = await (from rp in _context.RolePermission.AsNoTracking()
                                join p in _context.Page.AsNoTracking() on rp.PageId equals p.Id
                                where roleIds.Contains(rp.RoleId)
                                select p.Route).Distinct().ToListAsync();
            return new UserAccess { IsAdmin = false, Routes = routes };
        }
    }
}
