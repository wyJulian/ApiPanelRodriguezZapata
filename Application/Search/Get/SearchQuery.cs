using Domain.Reports;
using MediatR;

namespace Application.Search.Get
{
    public class SearchQuery : IRequest<SearchDTO>
    {
        public int CurrentUserId { get; set; }
        public string? Q { get; set; }
    }
}
