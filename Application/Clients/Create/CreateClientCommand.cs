using Domain.Clients;
using MediatR;

namespace Application.Clients.Create
{
    public class CreateClientCommand : IRequest<ClientDTO>
    {
        public required string Name { get; set; }
        public string? TaxId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool ReportByMaterial { get; set; }
    }
}
