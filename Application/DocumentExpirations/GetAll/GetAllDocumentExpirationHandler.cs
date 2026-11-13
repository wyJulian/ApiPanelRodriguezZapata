using Domain.DocumentExpirations;
using MediatR;

namespace Application.DocumentExpirations.GetAll
{
    public class GetAllDocumentExpirationHandler : IRequestHandler<GetAllDocumentExpirationQuery, List<DocumentExpirationDTO>>
    {
        private readonly IDocumentExpirationRepository _repository;

        public GetAllDocumentExpirationHandler(IDocumentExpirationRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<DocumentExpirationDTO>> Handle(GetAllDocumentExpirationQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllDocumentExpirationsAsync(request.TruckId);
            return items.Select(x => new DocumentExpirationDTO
            {
                Id = x.Id,
                TruckId = x.TruckId,
                Document = x.Document,
                ExpirationDate = x.ExpirationDate,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
