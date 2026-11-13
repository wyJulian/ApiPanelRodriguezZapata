using Domain.Maintenances;
using MediatR;

namespace Application.Maintenances.GetById
{
    public class GetMaintenanceByIdQuery : IRequest<MaintenanceDTO?>
    {
        public int Id { get; set; }
    }
}
