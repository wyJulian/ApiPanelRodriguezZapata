using Domain.DocumentExpirations;
using MediatR;

namespace Application.DocumentExpirations.GetById
{
    public class GetDocumentExpirationByIdQuery : IRequest<DocumentExpirationDTO?>
    {
        public int Id { get; set; }
    }
}
