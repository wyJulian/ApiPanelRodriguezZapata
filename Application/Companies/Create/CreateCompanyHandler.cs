using Domain.Companies;
using FluentValidation;
using MediatR;

namespace Application.Companies.Create
{
    public class CreateCompanyHandler : IRequestHandler<CreateCompanyCommand, CompanyDTO>
    {
        private readonly ICompanyRepository _repository;
        private readonly IValidator<CreateCompanyCommand> _validator;

        public CreateCompanyHandler(ICompanyRepository repository, IValidator<CreateCompanyCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<CompanyDTO> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Company
            {
                Name = request.Name,
                TaxId = request.TaxId,
                Address = request.Address,
                City = request.City,
                Phones = request.Phones,
                Email = request.Email,
                Logo = request.Logo,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddCompanyAsync(entity);
            return new CompanyDTO
            {
                Id = created.Id,
                Name = created.Name,
                TaxId = created.TaxId,
                Address = created.Address,
                City = created.City,
                Phones = created.Phones,
                Email = created.Email,
                Logo = created.Logo,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
