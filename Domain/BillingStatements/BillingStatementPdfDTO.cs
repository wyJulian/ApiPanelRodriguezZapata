namespace Domain.BillingStatements
{
    public class BillingStatementPdfDTO
    {
        public required string FileName { get; set; }
        public required Stream Content { get; set; }
    }
}
