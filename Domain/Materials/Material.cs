namespace Domain.Materials
{
    public class Material
    {
        public int Id { get; set; }
        public int WorksiteId { get; set; }
        public required string Name { get; set; }
        public decimal? DensityTonsPerM3 { get; set; }
        public decimal? PricePerM3 { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
