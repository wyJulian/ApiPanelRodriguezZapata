using MediatR;

namespace Application.Maintenances.Delete
{
    public class DeleteMaintenanceCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
