namespace Domain.Reports
{
    public class ClientStatementRelationDTO
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public DateOnly Date { get; set; }
        public required string Worksites { get; set; }
        public int TripCount { get; set; }
        public decimal Total { get; set; }
    }
}
