using Domain.DocumentExpirations;
using MediatR;

namespace Application.DocumentExpirations.Update
{
    public class UpdateDocumentExpirationCommand : IRequest<DocumentExpirationDTO?>
    {
        public int Id { get; set; }
        public int TruckId { get; set; }
        public required string Document { get; set; }
        public DateOnly ExpirationDate { get; set; }
    }
}
