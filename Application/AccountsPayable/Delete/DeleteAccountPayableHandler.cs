using Domain.AccountPayablePayments;
using Domain.AccountsPayable;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.AccountsPayable.Delete
{
    public class DeleteAccountPayableHandler : IRequestHandler<DeleteAccountPayableCommand, bool>
    {
        private readonly IAccountPayableRepository _repository;
        private readonly IAccountPayablePaymentRepository _paymentRepository;
        private readonly IValidator<DeleteAccountPayableCommand> _validator;

        public DeleteAccountPayableHandler(IAccountPayableRepository repository, IAccountPayablePaymentRepository paymentRepository, IValidator<DeleteAccountPayableCommand> validator)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;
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

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _paymentRepository.DeleteByAccountPayableIdAsync(request.Id);
            var deleted = await _repository.DeleteAccountPayableAsync(request.Id);
            scope.Complete();
            return deleted;
        }
    }
}
