namespace Domain.Users
{
    public class User
    {
        public int Id { get; set; }
        public required string Email { get; set; }
        public bool EmailConfirmed { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string LastName { get; set; }
        public string? SecondLastName { get; set; }
        public string? PhoneNumber { get; set; }
        public bool PhoneNumberConfirmed { get; set; }
        public required string PasswordHash { get; set; }
        public string FullName => string.Join(" ", new[] { FirstName, MiddleName, LastName, SecondLastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
        public bool IsActive { get; set; } = true;
        public int FailedLoginAttempts { get; set; }
        public DateTime? LockoutEnd { get; set; }
        public int TokenVersion { get; set; }
        public string? RecoveryCodeHash { get; set; }
        public DateTime? LastLoginDate { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
