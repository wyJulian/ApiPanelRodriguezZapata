using Domain.Materials;
using MediatR;

namespace Application.Materials.Create
{
    public class CreateMaterialCommand : IRequest<MaterialDTO>
    {
        public int WorksiteId { get; set; }
        public required string Name { get; set; }
        public decimal? DensityTonsPerM3 { get; set; }
        public decimal? PricePerM3 { get; set; }
    }
}
