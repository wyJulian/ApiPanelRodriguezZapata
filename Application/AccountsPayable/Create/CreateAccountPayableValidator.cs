using Domain.AccountsPayable;
using Domain.Expenses;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;

namespace Application.AccountsPayable.Create
{
    public class CreateAccountPayableValidator : AbstractValidator<CreateAccountPayableCommand>
    {
        private readonly ITruckRepository _truckRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IWorksiteRepository _worksiteRepository;

        public CreateAccountPayableValidator(ITruckRepository truckRepository, IExpenseRepository expenseRepository, IWorksiteRepository worksiteRepository)
        {
            _truckRepository = truckRepository;
            _expenseRepository = expenseRepository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.TruckId)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id!.Value) != null)
                .WithMessage(x => $"No se encontró la volqueta (código {x.TruckId}).")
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
                .WithMessage("El estado debe ser pendiente o pagado.");

            RuleFor(x => x.ExpenseId)
                .MustAsync(async (id, ct) => await _expenseRepository.GetExpenseByIdAsync(id!.Value) != null)
                .WithMessage(x => $"No se encontró el gasto (código {x.ExpenseId}).")
                .When(x => x.ExpenseId.HasValue);

            RuleFor(x => x.WorksiteId)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id!.Value) != null)
                .WithMessage(x => $"No se encontró la obra (código {x.WorksiteId}).")
                .When(x => x.WorksiteId.HasValue);
        }
    }
}
