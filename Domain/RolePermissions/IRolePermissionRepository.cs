namespace Domain.RolePermissions
{
    public interface IRolePermissionRepository
    {
        Task<List<RolePermission>> GetAllRolePermissionsAsync(int? roleId = null, int? pageId = null);
        Task<RolePermission> AddRolePermissionAsync(RolePermission entity);
        Task<int> DeleteByRoleIdAsync(int id);
        Task<int> CountByPageIdAsync(int id);
    }
}
