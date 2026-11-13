using Domain.Companies;
using FluentValidation;
using MediatR;

namespace Application.Companies.GetById
{
    public class GetCompanyByIdHandler : IRequestHandler<GetCompanyByIdQuery, CompanyDTO?>
    {
        private readonly ICompanyRepository _repository;
        private readonly IValidator<GetCompanyByIdQuery> _validator;

        public GetCompanyByIdHandler(ICompanyRepository repository, IValidator<GetCompanyByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<CompanyDTO?> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetCompanyByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            return new CompanyDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                TaxId = entity.TaxId,
                Address = entity.Address,
                City = entity.City,
                Phones = entity.Phones,
                Email = entity.Email,
                Logo = entity.Logo,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
