namespace Domain.WorksitePrices
{
    public class WorksitePriceDTO
    {
        public int Id { get; set; }
        public int WorksiteId { get; set; }
        public required string Material { get; set; }
        public decimal PricePerM3 { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
