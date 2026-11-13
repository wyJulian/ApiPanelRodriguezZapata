namespace Domain.BillingStatements
{
    public class BillingStatementExcelDTO
    {
        public required string FileName { get; set; }
        public required byte[] Content { get; set; }
    }
}
