namespace Domain.BillingStatementWorksites
{
    public class BillingStatementWorksite
    {
        public int Id { get; set; }
        public int BillingStatementId { get; set; }
        public int WorksiteId { get; set; }
        public string? LegacyId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
