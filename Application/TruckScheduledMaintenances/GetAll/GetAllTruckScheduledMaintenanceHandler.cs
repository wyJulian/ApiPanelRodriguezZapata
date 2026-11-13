using Domain.Trucks;
using MediatR;
using Domain.TruckScheduledMaintenances;

namespace Application.TruckScheduledMaintenances.GetAll
{
    public class GetAllTruckScheduledMaintenanceHandler : IRequestHandler<GetAllTruckScheduledMaintenanceQuery, List<TruckScheduledMaintenanceDTO>>
    {
        private readonly ITruckScheduledMaintenanceRepository _repository;

        public GetAllTruckScheduledMaintenanceHandler(ITruckScheduledMaintenanceRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TruckScheduledMaintenanceDTO>> Handle(GetAllTruckScheduledMaintenanceQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllTruckScheduledMaintenancesAsync(request.TruckId);
            return items.Select(x => new TruckScheduledMaintenanceDTO
            {
                Id = x.Id,
                TruckId = x.TruckId,
                Activity = x.Activity,
                IntervalKm = x.IntervalKm,
                LastKm = x.LastKm,
                NextKm = x.NextKm,
                Date = x.Date,
                Notes = x.Notes,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
