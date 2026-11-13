using Domain.AccountsPayable;
using Domain.Expenses;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.AccountsPayable.Pay
{
    public class PayAccountPayableHandler : IRequestHandler<PayAccountPayableCommand, AccountPayableDTO?>
    {
        private readonly IAccountPayableRepository _repository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IValidator<PayAccountPayableCommand> _validator;

        public PayAccountPayableHandler(IAccountPayableRepository repository, IExpenseRepository expenseRepository, IValidator<PayAccountPayableCommand> validator)
        {
            _repository = repository;
            _expenseRepository = expenseRepository;
            _validator = validator;
        }

        public async Task<AccountPayableDTO?> Handle(PayAccountPayableCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetAccountPayableByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var expense = await _expenseRepository.AddExpenseAsync(new Expense
            {
                Date = request.PaidDate,
                TruckId = entity.TruckId,
                Category = entity.Category,
                Description = entity.Description,
                Supplier = entity.Supplier,
                Amount = entity.Amount,
                WorksiteId = entity.WorksiteId,
                CreatedDate = DateTime.UtcNow
            });

            entity.Status = "paid";
            entity.PaidDate = request.PaidDate;
            entity.ExpenseId = expense.Id;
            entity.ModifiedDate = DateTime.UtcNow;
            var updated = await _repository.UpdateAccountPayableAsync(entity);

            scope.Complete();

            return new AccountPayableDTO
            {
                Id = updated.Id,
                Date = updated.Date,
                TruckId = updated.TruckId,
                Category = updated.Category,
                Description = updated.Description,
                Supplier = updated.Supplier,
                SupplierInvoice = updated.SupplierInvoice,
                Amount = updated.Amount,
                TermDays = updated.TermDays,
                Status = updated.Status,
                PaidDate = updated.PaidDate,
                ExpenseId = updated.ExpenseId,
                WorksiteId = updated.WorksiteId,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
