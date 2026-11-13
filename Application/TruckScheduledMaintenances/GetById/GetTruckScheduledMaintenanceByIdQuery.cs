using Domain.Trucks;
using MediatR;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.GetById
{
    public class GetTruckScheduledMaintenanceByIdQuery : IRequest<TruckScheduledMaintenanceDTO?>
    {
        public int Id { get; set; }
    }
}
