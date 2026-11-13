using Domain.Worksites;
using MediatR;

namespace Application.Worksites.GetById
{
    public class GetWorksiteByIdQuery : IRequest<WorksiteDTO?>
    {
        public int Id { get; set; }
    }
}
