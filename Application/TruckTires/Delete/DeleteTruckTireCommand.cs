using MediatR;

namespace Application.TruckTires.Delete
{
    public class DeleteTruckTireCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
