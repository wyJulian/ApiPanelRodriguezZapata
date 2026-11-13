using MediatR;

namespace Application.WorksitePrices.Delete
{
    public class DeleteWorksitePriceCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
