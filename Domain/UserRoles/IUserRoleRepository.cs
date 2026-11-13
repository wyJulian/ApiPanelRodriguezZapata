namespace Domain.UserRoles
{
    public interface IUserRoleRepository
    {
        Task<List<UserRoleDTO>> GetAllUserRolesAsync(int? userId = null);
        Task<UserRole> AddUserRoleAsync(UserRole entity);
        Task<int> DeleteByUserIdAsync(int id);
        Task<int> CountByRoleIdAsync(int id);
        Task<UserAccess> GetAccessByUserIdAsync(int userId);
    }
}
