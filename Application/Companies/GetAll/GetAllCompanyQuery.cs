using Domain.Companies;
using MediatR;

namespace Application.Companies.GetAll
{
    public class GetAllCompanyQuery : IRequest<List<CompanyDTO>>
    {

    }
}
