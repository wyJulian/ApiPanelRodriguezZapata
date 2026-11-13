using Domain.AccountsPayable;
using Domain.Expenses;
using Domain.Maintenances;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.Expenses.Delete
{
    public class DeleteExpenseHandler : IRequestHandler<DeleteExpenseCommand, bool>
    {
        private readonly IExpenseRepository _repository;
        private readonly IValidator<DeleteExpenseCommand> _validator;
        private readonly IMaintenanceRepository _maintenanceRepository;
        private readonly IAccountPayableRepository _accountPayableRepository;

        public DeleteExpenseHandler(IExpenseRepository repository, IValidator<DeleteExpenseCommand> validator, IMaintenanceRepository maintenanceRepository, IAccountPayableRepository accountPayableRepository)
        {
            _repository = repository;
            _validator = validator;
            _maintenanceRepository = maintenanceRepository;
            _accountPayableRepository = accountPayableRepository;
        }

        public async Task<bool> Handle(DeleteExpenseCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            if (await _repository.GetExpenseByIdAsync(request.Id) == null)
            {
                return false;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            await _maintenanceRepository.ClearByExpenseIdAsync(request.Id);
            await _accountPayableRepository.ClearByExpenseIdAsync(request.Id);
            var deleted = await _repository.DeleteExpenseAsync(request.Id);
            scope.Complete();
            return deleted;
        }
    }
}
