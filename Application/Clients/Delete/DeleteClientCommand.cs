using MediatR;

namespace Application.Clients.Delete
{
    public class DeleteClientCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
