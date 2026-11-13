namespace Domain.UserRoles
{
    public class UserAccess
    {
        public bool IsAdmin { get; set; }
        public List<string> Routes { get; set; } = new();
    }
}
