using Domain.Companies;
using MediatR;

namespace Application.Companies.GetById
{
    public class GetCompanyByIdQuery : IRequest<CompanyDTO?>
    {
        public int Id { get; set; }
    }
}
