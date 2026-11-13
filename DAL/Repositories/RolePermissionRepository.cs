using Domain.RolePermissions;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class RolePermissionRepository : IRolePermissionRepository
    {
        private readonly ApplicationDbContext _context;

        public RolePermissionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RolePermission>> GetAllRolePermissionsAsync(int? roleId = null, int? pageId = null) =>
            await _context.RolePermission.AsNoTracking()
                .Where(x => (roleId == null || x.RoleId == roleId) && (pageId == null || x.PageId == pageId))
                .ToListAsync();

        public async Task<RolePermission> AddRolePermissionAsync(RolePermission entity)
        {
            var result = await _context.RolePermission.AddAsync(entity);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<int> DeleteByRoleIdAsync(int id)
        {
            var items = await _context.RolePermission.Where(x => x.RoleId == id).ToListAsync();
            _context.RolePermission.RemoveRange(items);
            await _context.SaveChangesAsync();
            return items.Count;
        }

        public async Task<int> CountByPageIdAsync(int id) => await _context.RolePermission.CountAsync(x => x.PageId == id);
    }
}
