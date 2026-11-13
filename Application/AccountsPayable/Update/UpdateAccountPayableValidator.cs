using Domain.AccountPayablePayments;
using Domain.AccountsPayable;
using Domain.Expenses;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;

namespace Application.AccountsPayable.Update
{
    public class UpdateAccountPayableValidator : AbstractValidator<UpdateAccountPayableCommand>
    {
        private readonly ITruckRepository _truckRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IWorksiteRepository _worksiteRepository;
        private readonly IAccountPayableRepository _repository;
        private readonly IAccountPayablePaymentRepository _paymentRepository;

        public UpdateAccountPayableValidator(ITruckRepository truckRepository, IExpenseRepository expenseRepository, IWorksiteRepository worksiteRepository, IAccountPayableRepository repository, IAccountPayablePaymentRepository paymentRepository)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;
            _truckRepository = truckRepository;
            _expenseRepository = expenseRepository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("AccountPayable ID must be greater than 0.");

            RuleFor(x => x).CustomAsync(async (command, context, ct) =>
            {
                var current = await _repository.GetAccountPayableByIdAsync(command.Id);
                if (current == null || current.Amount == command.Amount)
                {
                    return;
                }

                if (await _paymentRepository.SumByAccountPayableIdAsync(current.Id) > 0)
                {
                    context.AddFailure("Amount", "Cannot change the Amount: the AccountPayable already has payments.");
                }
            });

            RuleFor(x => x.TruckId)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Truck record {x.TruckId} does not exist.")
                .When(x => x.TruckId.HasValue);

            RuleFor(x => x.Category)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);

            RuleFor(x => x.Supplier)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.SupplierInvoice)
                .MaximumLength(50);

            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.TermDays)
                .GreaterThanOrEqualTo(0)
                .When(x => x.TermDays.HasValue);

            RuleFor(x => x.Status)
                .NotEmpty()
                .MaximumLength(20);

            RuleFor(x => x.Status)
                .Must(v => new[] { "pending", "paid" }.Contains(v))
                .WithMessage("Status must be one of: pending, paid.");

            RuleFor(x => x.ExpenseId)
                .MustAsync(async (id, ct) => await _expenseRepository.GetExpenseByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Expense record {x.ExpenseId} does not exist.")
                .When(x => x.ExpenseId.HasValue);

            RuleFor(x => x.WorksiteId)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Worksite record {x.WorksiteId} does not exist.")
                .When(x => x.WorksiteId.HasValue);
        }
    }
}
