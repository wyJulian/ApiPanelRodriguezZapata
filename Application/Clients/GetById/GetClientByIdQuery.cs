using Domain.Clients;
using MediatR;

namespace Application.Clients.GetById
{
    public class GetClientByIdQuery : IRequest<ClientDTO?>
    {
        public int Id { get; set; }
    }
}
