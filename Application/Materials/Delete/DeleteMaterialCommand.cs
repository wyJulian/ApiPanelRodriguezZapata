using MediatR;

namespace Application.Materials.Delete
{
    public class DeleteMaterialCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
