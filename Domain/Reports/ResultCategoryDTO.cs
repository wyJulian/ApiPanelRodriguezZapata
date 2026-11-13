namespace Domain.Reports
{
    public class ResultCategoryDTO
    {
        public required string Category { get; set; }
        public decimal Total { get; set; }
        public required List<CategoryAmountDTO> Amounts { get; set; }
    }
}
