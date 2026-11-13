using Domain.DocumentExpirations;
using MediatR;

namespace Application.DocumentExpirations.GetAll
{
    public class GetAllDocumentExpirationQuery : IRequest<List<DocumentExpirationDTO>>
    {
        public int? TruckId { get; set; }
    }
}
