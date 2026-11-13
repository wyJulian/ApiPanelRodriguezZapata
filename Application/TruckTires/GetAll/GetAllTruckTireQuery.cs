using Domain.Trucks;
using MediatR;
using Domain.TruckTires;

namespace Application.TruckTires.GetAll
{
    public class GetAllTruckTireQuery : IRequest<List<TruckTireDTO>>
    {
        public int? TruckId { get; set; }
    }
}
