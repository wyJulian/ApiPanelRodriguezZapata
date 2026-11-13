using Domain.AccountPayablePayments;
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
        private readonly IAccountPayablePaymentRepository _paymentRepository;

        public DeleteExpenseHandler(IExpenseRepository repository, IValidator<DeleteExpenseCommand> validator, IMaintenanceRepository maintenanceRepository, IAccountPayableRepository accountPayableRepository, IAccountPayablePaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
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

            var affected = (await _paymentRepository.GetAllAccountPayablePaymentsAsync(expenseId: request.Id)).Select(x => x.AccountPayableId).Distinct().ToList();
            await _paymentRepository.DeleteByExpenseIdAsync(request.Id);
            foreach (var payableId in affected)
            {
                var payable = await _accountPayableRepository.GetAccountPayableByIdAsync(payableId);
                if (payable == null || payable.Status != "paid")
                {
                    continue;
                }

                if (await _paymentRepository.SumByAccountPayableIdAsync(payableId) < payable.Amount)
                {
                    payable.Status = "pending";
                    payable.ModifiedDate = DateTime.UtcNow;
                    await _accountPayableRepository.UpdateAccountPayableAsync(payable);
                }
            }

            await _maintenanceRepository.ClearByExpenseIdAsync(request.Id);
            await _accountPayableRepository.ClearByExpenseIdAsync(request.Id);
            var deleted = await _repository.DeleteExpenseAsync(request.Id);
            scope.Complete();
            return deleted;
        }
    }
}
