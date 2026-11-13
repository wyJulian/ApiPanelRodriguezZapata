using Domain.Companies;
using MediatR;

namespace Application.Companies.Update
{
    public class UpdateCompanyCommand : IRequest<CompanyDTO?>
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? TaxId { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Phones { get; set; }
        public string? Email { get; set; }
        public string? Logo { get; set; }
    }
}
