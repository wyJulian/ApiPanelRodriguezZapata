using Domain.Clients;
using MediatR;

namespace Application.Clients.GetAll
{
    public class GetAllClientHandler : IRequestHandler<GetAllClientQuery, List<ClientDTO>>
    {
        private readonly IClientRepository _repository;

        public GetAllClientHandler(IClientRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ClientDTO>> Handle(GetAllClientQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllClientsAsync();
            return items.Select(x => new ClientDTO
            {
                Id = x.Id,
                Name = x.Name,
                TaxId = x.TaxId,
                Phone = x.Phone,
                Email = x.Email,
                ReportByMaterial = x.ReportByMaterial,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
