using Domain.Worksites;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.GetAll
{
    public class GetAllWorksitePriceQuery : IRequest<List<WorksitePriceDTO>>
    {
        public int? WorksiteId { get; set; }
    }
}
