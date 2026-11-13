using Domain.Worksites;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.GetAll
{
    public class GetAllWorksitePriceHandler : IRequestHandler<GetAllWorksitePriceQuery, List<WorksitePriceDTO>>
    {
        private readonly IWorksitePriceRepository _repository;

        public GetAllWorksitePriceHandler(IWorksitePriceRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<WorksitePriceDTO>> Handle(GetAllWorksitePriceQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllWorksitePricesAsync(request.WorksiteId);
            return items.Select(x => new WorksitePriceDTO
            {
                Id = x.Id,
                WorksiteId = x.WorksiteId,
                Material = x.Material,
                PricePerM3 = x.PricePerM3,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
