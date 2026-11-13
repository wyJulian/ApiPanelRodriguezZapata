using Domain.Pages;
using MediatR;

namespace Application.Pages.GetAll
{
    public class GetAllPageHandler : IRequestHandler<GetAllPageQuery, List<PageDTO>>
    {
        private readonly IPageRepository _repository;

        public GetAllPageHandler(IPageRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<PageDTO>> Handle(GetAllPageQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllPagesAsync();
            return items.Select(x => new PageDTO
            {
                Id = x.Id,
                Name = x.Name,
                Route = x.Route,
                Description = x.Description,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
