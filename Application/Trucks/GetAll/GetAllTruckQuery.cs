using Domain.Trucks;
using MediatR;

namespace Application.Trucks.GetAll
{
    public class GetAllTruckQuery : IRequest<List<TruckDTO>>
    {

    }
}
