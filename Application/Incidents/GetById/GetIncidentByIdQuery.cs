using Domain.Incidents;
using MediatR;

namespace Application.Incidents.GetById
{
    public class GetIncidentByIdQuery : IRequest<IncidentDTO?>
    {
        public int Id { get; set; }
    }
}
