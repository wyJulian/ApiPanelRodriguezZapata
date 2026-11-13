using Domain.Trips;
using MediatR;

namespace Application.Trips.GetById
{
    public class GetTripByIdQuery : IRequest<TripDTO?>
    {
        public int Id { get; set; }
    }
}
