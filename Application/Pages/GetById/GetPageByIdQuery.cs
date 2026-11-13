using Domain.Pages;
using MediatR;

namespace Application.Pages.GetById
{
    public class GetPageByIdQuery : IRequest<PageDTO?>
    {
        public int Id { get; set; }
    }
}
