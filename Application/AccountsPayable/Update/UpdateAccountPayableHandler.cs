using Domain.AccountPayablePayments;
using Domain.AccountsPayable;
using Domain.Expenses;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.AccountsPayable.Update
{
    public class UpdateAccountPayableHandler : IRequestHandler<UpdateAccountPayableCommand, AccountPayableDTO?>
    {
        private readonly IAccountPayableRepository _repository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IAccountPayablePaymentRepository _paymentRepository;
        private readonly IValidator<UpdateAccountPayableCommand> _validator;

        public UpdateAccountPayableHandler(IAccountPayableRepository repository, IExpenseRepository expenseRepository, IAccountPayablePaymentRepository paymentRepository, IValidator<UpdateAccountPayableCommand> validator)
        {
            _repository = repository;
            _expenseRepository = expenseRepository;
            _paymentRepository = paymentRepository;
            _validator = validator;
        }

        public async Task<AccountPayableDTO?> Handle(UpdateAccountPayableCommand request, CancellationToken cancellationToken)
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

            var payments = await _paymentRepository.GetAllAccountPayablePaymentsAsync(entity.Id);
            var linkedExpense = entity.ExpenseId.HasValue ? await _expenseRepository.GetExpenseByIdAsync(entity.ExpenseId.Value) : null;

            entity.Date = request.Date;
            entity.TruckId = request.TruckId;
            entity.Category = request.Category;
            entity.Description = request.Description;
            entity.Supplier = request.Supplier;
            entity.SupplierInvoice = request.SupplierInvoice;
            entity.Amount = request.Amount;
            entity.TermDays = request.TermDays;
            entity.WorksiteId = request.WorksiteId;
            entity.ModifiedDate = DateTime.UtcNow;

            if (payments.Count > 0)
            {
                foreach (var payment in payments)
                {
                    var expense = await _expenseRepository.GetExpenseByIdAsync(payment.ExpenseId);
                    if (expense == null)
                    {
                        continue;
                    }

                    expense.TruckId = entity.TruckId;
                    expense.Category = entity.Category;
                    expense.Description = entity.Description;
                    expense.Supplier = entity.Supplier;
                    expense.WorksiteId = entity.WorksiteId;
                    expense.ModifiedDate = DateTime.UtcNow;
                    await _expenseRepository.UpdateExpenseAsync(expense);
                }
            }
            else if (linkedExpense == null)
            {
                entity.Status = request.Status;
                entity.PaidDate = request.PaidDate;
                entity.ExpenseId = request.ExpenseId;
            }
            else
            {
                entity.PaidDate = request.PaidDate ?? entity.PaidDate;

                linkedExpense.Date = entity.PaidDate ?? linkedExpense.Date;
                linkedExpense.TruckId = entity.TruckId;
                linkedExpense.Category = entity.Category;
                linkedExpense.Description = entity.Description;
                linkedExpense.Supplier = entity.Supplier;
                linkedExpense.Amount = entity.Amount;
                linkedExpense.WorksiteId = entity.WorksiteId;
                linkedExpense.ModifiedDate = DateTime.UtcNow;
                await _expenseRepository.UpdateExpenseAsync(linkedExpense);
            }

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
                PaidAmount = payments.Count > 0 ? payments.Sum(p => p.Amount) : (updated.Status == "paid" ? updated.Amount : 0m),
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
