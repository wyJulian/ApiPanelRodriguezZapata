namespace Domain.Reports
{
    public class ClientStatementWorksiteDTO
    {
        public required string Name { get; set; }
        public decimal Unbilled { get; set; }
        public decimal WithoutStatement { get; set; }
        public decimal Billed { get; set; }
    }
}
