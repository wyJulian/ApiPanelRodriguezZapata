using MediatR;

namespace Application.Pages.Delete
{
    public class DeletePageCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
