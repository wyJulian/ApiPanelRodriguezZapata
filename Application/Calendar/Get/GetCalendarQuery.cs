using Domain.Reports;
using MediatR;

namespace Application.Calendar.Get
{
    public class GetCalendarQuery : IRequest<CalendarDTO>
    {
        public string? Month { get; set; }
    }
}
