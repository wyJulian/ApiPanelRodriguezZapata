using Domain.MonthlyOperations;
using MediatR;

namespace Application.MonthlyOperations.GetAll
{
    public class GetAllMonthlyOperationHandler : IRequestHandler<GetAllMonthlyOperationQuery, List<MonthlyOperationDTO>>
    {
        private readonly IMonthlyOperationRepository _repository;

        public GetAllMonthlyOperationHandler(IMonthlyOperationRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MonthlyOperationDTO>> Handle(GetAllMonthlyOperationQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllMonthlyOperationsAsync(request.TruckId);
            return items.Select(x => new MonthlyOperationDTO
            {
                Id = x.Id,
                TruckId = x.TruckId,
                Month = x.Month,
                StartKm = x.StartKm,
                EndKm = x.EndKm,
                Gallons = x.Gallons,
                Days = x.Days,
                Hours = x.Hours,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
