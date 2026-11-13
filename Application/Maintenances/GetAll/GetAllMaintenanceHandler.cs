using Domain.Maintenances;
using MediatR;

namespace Application.Maintenances.GetAll
{
    public class GetAllMaintenanceHandler : IRequestHandler<GetAllMaintenanceQuery, List<MaintenanceDTO>>
    {
        private readonly IMaintenanceRepository _repository;

        public GetAllMaintenanceHandler(IMaintenanceRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MaintenanceDTO>> Handle(GetAllMaintenanceQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllMaintenancesAsync(request.TruckId, request.ExpenseId);
            return items.Select(x => new MaintenanceDTO
            {
                Id = x.Id,
                TruckId = x.TruckId,
                Date = x.Date,
                Km = x.Km,
                Type = x.Type,
                System = x.System,
                Description = x.Description,
                Parts = x.Parts,
                Workshop = x.Workshop,
                Amount = x.Amount,
                ScheduledActivity = x.ScheduledActivity,
                ExpenseId = x.ExpenseId,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
