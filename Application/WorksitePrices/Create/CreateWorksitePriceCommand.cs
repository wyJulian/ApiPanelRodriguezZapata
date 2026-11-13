using Domain.Worksites;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.Create
{
    public class CreateWorksitePriceCommand : IRequest<WorksitePriceDTO>
    {
        public int WorksiteId { get; set; }
        public required string Material { get; set; }
        public decimal PricePerM3 { get; set; }
    }
}
