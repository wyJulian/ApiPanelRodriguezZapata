using Domain.Worksites;
using MediatR;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.Update
{
    public class UpdateWorksitePriceCommand : IRequest<WorksitePriceDTO?>
    {
        public int Id { get; set; }
        public int WorksiteId { get; set; }
        public required string Material { get; set; }
        public decimal PricePerM3 { get; set; }
    }
}
