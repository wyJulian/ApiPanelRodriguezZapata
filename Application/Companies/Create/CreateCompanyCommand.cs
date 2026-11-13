using Domain.Companies;
using MediatR;

namespace Application.Companies.Create
{
    public class CreateCompanyCommand : IRequest<CompanyDTO>
    {
        public required string Name { get; set; }
        public string? TaxId { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phones { get; set; }
        public string? Email { get; set; }
        public string? Logo { get; set; }
    }
}
