using Domain.Materials;
using MediatR;

namespace Application.Materials.Update
{
    public class UpdateMaterialCommand : IRequest<MaterialDTO?>
    {
        public int Id { get; set; }
        public int WorksiteId { get; set; }
        public required string Name { get; set; }
        public decimal? DensityTonsPerM3 { get; set; }
        public decimal? PricePerM3 { get; set; }
    }
}
