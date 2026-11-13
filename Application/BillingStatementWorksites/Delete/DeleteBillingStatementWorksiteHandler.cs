using Domain.BillingStatements;
using FluentValidation;
using MediatR;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatementWorksites.Delete
{
    public class DeleteBillingStatementWorksiteHandler : IRequestHandler<DeleteBillingStatementWorksiteCommand, bool>
    {
        private readonly IBillingStatementWorksiteRepository _repository;
        private readonly IValidator<DeleteBillingStatementWorksiteCommand> _validator;


        public DeleteBillingStatementWorksiteHandler(IBillingStatementWorksiteRepository repository, IValidator<DeleteBillingStatementWorksiteCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteBillingStatementWorksiteCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetBillingStatementWorksiteByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteBillingStatementWorksiteAsync(request.Id);
        }
    }
}
