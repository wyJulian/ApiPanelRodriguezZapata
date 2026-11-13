using Domain.Incidents;
using MediatR;

namespace Application.Incidents.GetAll
{
    public class GetAllIncidentQuery : IRequest<List<IncidentDTO>>
    {
        public int? TruckId { get; set; }
    }
}
