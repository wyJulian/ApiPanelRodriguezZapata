using Domain.Worksites;
using MediatR;

namespace Application.Worksites.GetAll
{
    public class GetAllWorksiteHandler : IRequestHandler<GetAllWorksiteQuery, List<WorksiteDTO>>
    {
        private readonly IWorksiteRepository _repository;

        public GetAllWorksiteHandler(IWorksiteRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<WorksiteDTO>> Handle(GetAllWorksiteQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllWorksitesAsync(request.ClientId);
            return items.Select(x => new WorksiteDTO
            {
                Id = x.Id,
                ClientId = x.ClientId,
                Name = x.Name,
                Location = x.Location,
                Contact = x.Contact,
                Phone = x.Phone,
                Email = x.Email,
                Status = x.Status,
                ChargeType = x.ChargeType,
                KmTariff = x.KmTariff,
                DefaultKm = x.DefaultKm,
                TripPrice = x.TripPrice,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
