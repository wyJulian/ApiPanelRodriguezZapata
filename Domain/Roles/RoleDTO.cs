namespace Domain.Roles
{
    public class RoleDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsSystem { get; set; }
        public List<int> PageIds { get; set; } = new();
        public int UserCount { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
