using Domain.Maintenances;
using MediatR;

namespace Application.Maintenances.GetAll
{
    public class GetAllMaintenanceQuery : IRequest<List<MaintenanceDTO>>
    {
        public int? TruckId { get; set; }
        public int? ExpenseId { get; set; }
    }
}
