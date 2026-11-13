using Domain.AccountsPayable;
using FluentValidation;
using MediatR;

namespace Application.AccountsPayable.Delete
{
    public class DeleteAccountPayableHandler : IRequestHandler<DeleteAccountPayableCommand, bool>
    {
        private readonly IAccountPayableRepository _repository;
        private readonly IValidator<DeleteAccountPayableCommand> _validator;


        public DeleteAccountPayableHandler(IAccountPayableRepository repository, IValidator<DeleteAccountPayableCommand> validator)
        {
            _repository = repository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteAccountPayableCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetAccountPayableByIdAsync(request.Id) == null)
            {
                return false;
            }


            return await _repository.DeleteAccountPayableAsync(request.Id);
        }
    }
}
