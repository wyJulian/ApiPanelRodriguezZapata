using Domain.Pages;
using MediatR;

namespace Application.Pages.GetAll
{
    public class GetAllPageQuery : IRequest<List<PageDTO>>
    {
    }
}
