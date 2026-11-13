using MediatR;

namespace Application.Trips.Delete
{
    public class DeleteTripCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
