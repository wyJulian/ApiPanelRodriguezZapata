namespace Domain.Clients
{
    public class Client
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? TaxId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool ReportByMaterial { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
