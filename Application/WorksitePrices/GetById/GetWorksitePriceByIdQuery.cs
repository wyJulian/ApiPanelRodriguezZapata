using Domain.Worksites;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.GetById
{
    public class GetWorksitePriceByIdQuery : IRequest<WorksitePriceDTO?>
    {
        public int Id { get; set; }
    }
}
