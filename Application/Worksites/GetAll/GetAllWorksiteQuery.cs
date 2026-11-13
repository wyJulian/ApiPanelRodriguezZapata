using Domain.Worksites;
using MediatR;

namespace Application.Worksites.GetAll
{
    public class GetAllWorksiteQuery : IRequest<List<WorksiteDTO>>
    {
        public int? ClientId { get; set; }
    }
}
