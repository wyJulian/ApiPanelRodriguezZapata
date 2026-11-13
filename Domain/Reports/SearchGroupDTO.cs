namespace Domain.Reports
{
    public class SearchGroupDTO
    {
        public required string Group { get; set; }
        public int Total { get; set; }
        public required List<SearchItemDTO> Items { get; set; }
    }
}
