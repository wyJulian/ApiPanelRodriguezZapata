namespace Domain.Companies
{
    public class Company
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? TaxId { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phones { get; set; }
        public string? Email { get; set; }
        public string? Logo { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
