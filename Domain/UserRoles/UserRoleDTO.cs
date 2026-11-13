namespace Domain.UserRoles
{
    public class UserRoleDTO
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public required string RoleName { get; set; }
        public bool IsSystem { get; set; }
    }
}
