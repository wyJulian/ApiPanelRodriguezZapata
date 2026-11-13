using Domain.Expenses;
using Domain.Maintenances;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.Maintenances.Delete
{
    public class DeleteMaintenanceHandler : IRequestHandler<DeleteMaintenanceCommand, bool>
    {
        private readonly IMaintenanceRepository _repository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IValidator<DeleteMaintenanceCommand> _validator;


        public DeleteMaintenanceHandler(IMaintenanceRepository repository, IExpenseRepository expenseRepository, IValidator<DeleteMaintenanceCommand> validator)
        {
            _repository = repository;
            _expenseRepository = expenseRepository;
            _validator = validator;

        }

        public async Task<bool> Handle(DeleteMaintenanceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetMaintenanceByIdAsync(request.Id);
            if (entity == null)
            {
                return false;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var deleted = await _repository.DeleteMaintenanceAsync(request.Id);
            if (entity.ExpenseId != null)
            {
                await _expenseRepository.DeleteExpenseAsync(entity.ExpenseId.Value);
            }

            scope.Complete();
            return deleted;
        }
    }
}
