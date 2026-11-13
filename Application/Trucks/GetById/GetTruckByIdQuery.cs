using Domain.Trucks;
using MediatR;

namespace Application.Trucks.GetById
{
    public class GetTruckByIdQuery : IRequest<TruckDTO?>
    {
        public int Id { get; set; }
    }
}
