using Domain.Incidents;
using MediatR;

namespace Application.Incidents.Update
{
    public class UpdateIncidentCommand : IRequest<IncidentDTO?>
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public DateOnly Date { get; set; }
        public required string Text { get; set; }
        public string? ReportedBy { get; set; }
    }
}
