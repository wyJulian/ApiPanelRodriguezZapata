using Domain.DocumentExpirations;
using MediatR;

namespace Application.DocumentExpirations.Create
{
    public class CreateDocumentExpirationCommand : IRequest<DocumentExpirationDTO>
    {
        public int TruckId { get; set; }
        public required string Document { get; set; }
        public DateOnly ExpirationDate { get; set; }
    }
}
