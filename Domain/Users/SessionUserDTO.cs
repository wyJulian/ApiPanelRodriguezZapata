namespace Domain.Users
{
    public class SessionUserDTO
    {
        public int Id { get; set; }
        public required string Email { get; set; }
        public required string FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public bool EmailConfirmed { get; set; }
        public required List<string> Roles { get; set; }
    }
}
