using Domain.Companies;
using MediatR;

namespace Application.Companies.GetAll
{
    public class GetAllCompanyHandler : IRequestHandler<GetAllCompanyQuery, List<CompanyDTO>>
    {
        private readonly ICompanyRepository _repository;

        public GetAllCompanyHandler(ICompanyRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<CompanyDTO>> Handle(GetAllCompanyQuery request, CancellationToken cancellationToken)
        {
            var items = await _repository.GetAllCompaniesAsync();
            return items.Select(x => new CompanyDTO
            {
                Id = x.Id,
                Name = x.Name,
                TaxId = x.TaxId,
                Address = x.Address,
                City = x.City,
                Phones = x.Phones,
                Email = x.Email,
                Logo = x.Logo,
                CreatedDate = x.CreatedDate,
                ModifiedDate = x.ModifiedDate
            }).ToList();
        }
    }
}
