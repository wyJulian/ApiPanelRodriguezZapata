namespace Domain.Reports
{
    public class SearchItemDTO
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public string? Subtitle { get; set; }
    }
}
