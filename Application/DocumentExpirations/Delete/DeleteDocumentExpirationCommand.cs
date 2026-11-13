using MediatR;

namespace Application.DocumentExpirations.Delete
{
    public class DeleteDocumentExpirationCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
