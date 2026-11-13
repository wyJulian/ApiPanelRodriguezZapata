using Domain.Trucks;
using MediatR;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.GetAll
{
    public class GetAllTruckScheduledMaintenanceQuery : IRequest<List<TruckScheduledMaintenanceDTO>>
    {
        public int? TruckId { get; set; }
    }
}
