namespace Domain.Roles
{
    public interface IRoleRepository
    {
        Task<List<Role>> GetAllRolesAsync();
        Task<Role?> GetRoleByIdAsync(int id);
        Task<Role> AddRoleAsync(Role entity);
        Task<Role> UpdateRoleAsync(Role entity);
        Task<bool> DeleteRoleAsync(int id);
        Task<bool> ExistsByNameAsync(string name, int? exceptId = null);
    }
}
