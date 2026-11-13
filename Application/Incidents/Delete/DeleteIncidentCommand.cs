using MediatR;

namespace Application.Incidents.Delete
{
    public class DeleteIncidentCommand : IRequest<bool>
    {
        public int Id { get; set; }
    }
}
