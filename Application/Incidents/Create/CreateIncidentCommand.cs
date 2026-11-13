using Domain.Incidents;
using MediatR;

namespace Application.Incidents.Create
{
    public class CreateIncidentCommand : IRequest<IncidentDTO>
    {
        public int TruckId { get; set; }
        public DateOnly Date { get; set; }
        public required string Text { get; set; }
        public string? ReportedBy { get; set; }
    }
}
