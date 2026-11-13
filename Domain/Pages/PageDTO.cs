namespace Domain.Pages
{
    public class PageDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Route { get; set; }
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
