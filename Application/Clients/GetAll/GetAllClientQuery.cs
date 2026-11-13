using Domain.Clients;
using MediatR;

namespace Application.Clients.GetAll
{
    public class GetAllClientQuery : IRequest<List<ClientDTO>>
    {

    }
}
