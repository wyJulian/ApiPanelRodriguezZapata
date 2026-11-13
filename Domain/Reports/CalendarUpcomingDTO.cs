namespace Domain.Reports
{
    public class CalendarUpcomingDTO
    {
        public DateOnly Date { get; set; }
        public required string Type { get; set; }
        public required string Title { get; set; }
        public decimal? Amount { get; set; }
        public int DaysLeft { get; set; }
    }
}
