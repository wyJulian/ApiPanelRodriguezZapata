namespace Domain.Roles
{
    public class Role
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public bool IsSystem { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
