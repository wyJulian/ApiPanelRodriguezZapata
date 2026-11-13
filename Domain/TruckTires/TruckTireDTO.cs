namespace Domain.TruckTires
{
    public class TruckTireDTO
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public required string Position { get; set; }
        public string? Brand { get; set; }
        public decimal? TreadDepthMm { get; set; }
        public int? PressurePsi { get; set; }
        public string? Condition { get; set; }
        public string? Notes { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
