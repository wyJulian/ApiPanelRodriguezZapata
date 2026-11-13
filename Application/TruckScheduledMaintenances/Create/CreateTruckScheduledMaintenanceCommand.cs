using Domain.Trucks;
using MediatR;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.Create
{
    public class CreateTruckScheduledMaintenanceCommand : IRequest<TruckScheduledMaintenanceDTO>
    {
        public int TruckId { get; set; }
        public required string Activity { get; set; }
        public int? IntervalKm { get; set; }
        public int? LastKm { get; set; }
        public int? NextKm { get; set; }
        public DateOnly? Date { get; set; }
        public string? Notes { get; set; }
    }
}
