namespace Domain.Reports
{
    public class ClientTotalDTO
    {
        public int ClientId { get; set; }
        public required string Name { get; set; }
        public decimal Total { get; set; }
    }
}
