using Domain.Companies;
using FluentValidation;
using MediatR;

namespace Application.Companies.Update
{
    public class UpdateCompanyHandler : IRequestHandler<UpdateCompanyCommand, CompanyDTO?>
    {
        private readonly ICompanyRepository _repository;
        private readonly IValidator<UpdateCompanyCommand> _validator;

        public UpdateCompanyHandler(ICompanyRepository repository, IValidator<UpdateCompanyCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<CompanyDTO?> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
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

            entity.Name = request.Name;
            entity.TaxId = request.TaxId;
            entity.Address = request.Address;
            entity.City = request.City;
            entity.Phones = request.Phones;
            entity.Email = request.Email;
            entity.Logo = request.Logo;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateCompanyAsync(entity);
            return new CompanyDTO
            {
                Id = updated.Id,
                Name = updated.Name,
                TaxId = updated.TaxId,
                Address = updated.Address,
                City = updated.City,
                Phones = updated.Phones,
                Email = updated.Email,
                Logo = updated.Logo,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
