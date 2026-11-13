using MediatR;

namespace Application.Trucks.Delete
{
    public class DeleteTruckCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
