using Domain.Materials;
using MediatR;

namespace Application.Materials.GetAll
{
    public class GetAllMaterialQuery : IRequest<List<MaterialDTO>>
    {
        public int? WorksiteId { get; set; }
    }
}
