using Domain.Pages;
using MediatR;

namespace Application.Pages.Create
{
    public class CreatePageCommand : IRequest<PageDTO>
    {
        public required string Name { get; set; }
        public required string Route { get; set; }
        public string? Description { get; set; }
    }
}
