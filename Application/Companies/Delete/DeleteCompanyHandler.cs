using Domain.Companies;
using FluentValidation;
using MediatR;

namespace Application.Companies.Delete
{
    public class DeleteCompanyHandler : IRequestHandler<DeleteCompanyCommand, bool>
    {
        private readonly ICompanyRepository _repository;
        private readonly IValidator<DeleteCompanyCommand> _validator;


        public DeleteCompanyHandler(ICompanyRepository repository, IValidator<DeleteCompanyCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetCompanyByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteCompanyAsync(request.Id);
        }
    }
}
