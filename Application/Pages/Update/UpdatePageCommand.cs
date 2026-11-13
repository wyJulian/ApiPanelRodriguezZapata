using Domain.Pages;
using MediatR;

namespace Application.Pages.Update
{
    public class UpdatePageCommand : IRequest<PageDTO?>
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Description { get; set; }
    }
}
