using Domain.Materials;
using MediatR;

namespace Application.Materials.GetAll
{
    public class GetAllMaterialHandler : IRequestHandler<GetAllMaterialQuery, List<MaterialDTO>>
    {
        private readonly IMaterialRepository _repository;

        public GetAllMaterialHandler(IMaterialRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<MaterialDTO>> Handle(GetAllMaterialQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllMaterialsAsync(request.WorksiteId);
            return items.Select(x => new MaterialDTO
            {
                Id = x.Id,
                WorksiteId = x.WorksiteId,
                Name = x.Name,
                DensityTonsPerM3 = x.DensityTonsPerM3,
                PricePerM3 = x.PricePerM3,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
