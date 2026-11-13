using Domain.Incidents;
using MediatR;

namespace Application.Incidents.GetAll
{
    public class GetAllIncidentHandler : IRequestHandler<GetAllIncidentQuery, List<IncidentDTO>>
    {
        private readonly IIncidentRepository _repository;

        public GetAllIncidentHandler(IIncidentRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<IncidentDTO>> Handle(GetAllIncidentQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllIncidentsAsync(request.TruckId);
            return items.Select(x => new IncidentDTO
            {
                Id = x.Id,
                TruckId = x.TruckId,
                Date = x.Date,
                Text = x.Text,
                ReportedBy = x.ReportedBy,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
