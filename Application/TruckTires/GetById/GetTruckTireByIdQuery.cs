using Domain.Trucks;
using MediatR;
using Domain.TruckTires;

namespace Application.TruckTires.GetById
{
    public class GetTruckTireByIdQuery : IRequest<TruckTireDTO?>
    {
        public int Id { get; set; }
    }
}
