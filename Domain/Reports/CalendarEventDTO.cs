namespace Domain.Reports
{
    public class CalendarEventDTO
    {
        public DateOnly Date { get; set; }
        public required string Type { get; set; }
        public required string Title { get; set; }
        public decimal? Amount { get; set; }
        public bool Paid { get; set; }
    }
}
