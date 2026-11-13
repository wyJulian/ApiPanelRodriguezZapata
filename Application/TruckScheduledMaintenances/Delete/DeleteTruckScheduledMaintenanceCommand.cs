using MediatR;

namespace Application.TruckScheduledMaintenances.Delete
{
    public class DeleteTruckScheduledMaintenanceCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
