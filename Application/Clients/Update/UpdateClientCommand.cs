using Domain.Clients;
using MediatR;

namespace Application.Clients.Update
{
    public class UpdateClientCommand : IRequest<ClientDTO?>
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? TaxId { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public bool ReportByMaterial { get; set; }
    }
}
