using Domain.Expenses;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;

namespace Application.Expenses.Create
{
    public class CreateExpenseValidator : AbstractValidator<CreateExpenseCommand>
    {
        private readonly ITruckRepository _truckRepository;
        private readonly IWorksiteRepository _worksiteRepository;

        public CreateExpenseValidator(ITruckRepository truckRepository, IWorksiteRepository worksiteRepository)
        {
            _truckRepository = truckRepository;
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
                .MaximumLength(150);

            RuleFor(x => x.ReceiptNumber)
                .MaximumLength(50)
                .WithName("Número de comprobante");

            RuleFor(x => x.PaymentMethod)
                .MaximumLength(50);

            RuleFor(x => x.Subtotal)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Tax)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Withholding)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.CreditNote)
                .GreaterThanOrEqualTo(0);

            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.WorksiteId)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id!.Value) != null)
                .WithMessage(x => $"No se encontró la obra (código {x.WorksiteId}).")
                .When(x => x.WorksiteId.HasValue);
        }
    }
}
