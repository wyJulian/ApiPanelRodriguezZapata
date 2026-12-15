namespace Domain.Worksites
{
    public class Worksite
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public required string Name { get; set; }
        public string? Location { get; set; }
        public string? Contact { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public required string Status { get; set; }
        public string ChargeType { get; set; } = "material";
        public decimal? KmTariff { get; set; }
        public decimal? DefaultKm { get; set; }
        public decimal? TripPrice { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
