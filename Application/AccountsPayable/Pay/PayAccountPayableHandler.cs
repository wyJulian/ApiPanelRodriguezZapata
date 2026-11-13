using Domain.AccountPayablePayments;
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
        private readonly IAccountPayablePaymentRepository _paymentRepository;
        private readonly IValidator<PayAccountPayableCommand> _validator;

        public PayAccountPayableHandler(IAccountPayableRepository repository, IExpenseRepository expenseRepository, IAccountPayablePaymentRepository paymentRepository, IValidator<PayAccountPayableCommand> validator)
        {
            _repository = repository;
            _expenseRepository = expenseRepository;
            _paymentRepository = paymentRepository;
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

            var alreadyPaid = await _paymentRepository.SumByAccountPayableIdAsync(entity.Id);
            var amount = request.Amount ?? entity.Amount - alreadyPaid;
            var totalPaid = alreadyPaid + amount;

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var expense = await _expenseRepository.AddExpenseAsync(new Expense
            {
                Date = request.PaidDate,
                TruckId = entity.TruckId,
                Category = entity.Category,
                Description = entity.Description,
                Supplier = entity.Supplier,
                Amount = amount,
                WorksiteId = entity.WorksiteId,
                CreatedDate = DateTime.UtcNow
            });

            await _paymentRepository.AddAccountPayablePaymentAsync(new AccountPayablePayment
            {
                AccountPayableId = entity.Id,
                ExpenseId = expense.Id,
                Date = request.PaidDate,
                Amount = amount,
                CreatedDate = DateTime.UtcNow
            });

            entity.PaidDate = request.PaidDate;
            entity.ModifiedDate = DateTime.UtcNow;
            if (totalPaid >= entity.Amount)
            {
                entity.Status = "paid";
                entity.ExpenseId = expense.Id;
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
                PaidAmount = totalPaid,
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
