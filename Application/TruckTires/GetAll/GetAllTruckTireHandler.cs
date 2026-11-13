using Domain.Trucks;
using MediatR;
using Domain.TruckTires;

namespace Application.TruckTires.GetAll
{
    public class GetAllTruckTireHandler : IRequestHandler<GetAllTruckTireQuery, List<TruckTireDTO>>
    {
        private readonly ITruckTireRepository _repository;

        public GetAllTruckTireHandler(ITruckTireRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<TruckTireDTO>> Handle(GetAllTruckTireQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllTruckTiresAsync(request.TruckId);
            return items.Select(x => new TruckTireDTO
            {
                Id = x.Id,
                TruckId = x.TruckId,
                Position = x.Position,
                Brand = x.Brand,
                TreadDepthMm = x.TreadDepthMm,
                PressurePsi = x.PressurePsi,
                Condition = x.Condition,
                Notes = x.Notes,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
