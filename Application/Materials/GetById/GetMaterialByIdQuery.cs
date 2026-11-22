using Domain.Materials;
using MediatR;

namespace Application.Materials.GetById
{
    public class GetMaterialByIdQuery : IRequest<MaterialDTO?>
    {
        public int Id { get; set; }
    }
}
