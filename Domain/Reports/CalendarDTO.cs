namespace Domain.Reports
{
    public class CalendarDTO
    {
        public required string Month { get; set; }
        public required List<CalendarEventDTO> Events { get; set; }
        public required List<CalendarUpcomingDTO> Upcoming { get; set; }
    }
}
