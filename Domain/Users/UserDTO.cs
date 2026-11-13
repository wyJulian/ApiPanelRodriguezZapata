namespace Domain.Users
{
    public class UserDTO
    {
        public int Id { get; set; }
        public required string Email { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }
        public string? SecondLastName { get; set; }
        public string FullName => string.Join(" ", new[] { FirstName, MiddleName, LastName, SecondLastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
        public string? PhoneNumber { get; set; }
        public required List<int> RoleIds { get; set; }
        public required List<string> Roles { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
