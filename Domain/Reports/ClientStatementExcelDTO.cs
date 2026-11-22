namespace Domain.Reports
{
    public class ClientStatementExcelDTO
    {
        public required string FileName { get; set; }
        public required byte[] Content { get; set; }
    }
}
