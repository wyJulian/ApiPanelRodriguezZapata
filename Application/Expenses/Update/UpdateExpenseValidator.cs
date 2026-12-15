using Domain.AccountPayablePayments;
using Domain.AccountsPayable;
using Domain.Expenses;
using Domain.Maintenances;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;

namespace Application.Expenses.Update
{
    public class UpdateExpenseValidator : AbstractValidator<UpdateExpenseCommand>
    {
        private readonly ITruckRepository _truckRepository;
        private readonly IWorksiteRepository _worksiteRepository;
        private readonly IAccountPayablePaymentRepository _paymentRepository;
        private readonly IMaintenanceRepository _maintenanceRepository;
        private readonly IAccountPayableRepository _accountPayableRepository;

        public UpdateExpenseValidator(ITruckRepository truckRepository, IWorksiteRepository worksiteRepository, IAccountPayablePaymentRepository paymentRepository, IMaintenanceRepository maintenanceRepository, IAccountPayableRepository accountPayableRepository)
        {
            _truckRepository = truckRepository;
            _worksiteRepository = worksiteRepository;
            _paymentRepository = paymentRepository;
            _maintenanceRepository = maintenanceRepository;
            _accountPayableRepository = accountPayableRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var linked = (await _paymentRepository.GetAllAccountPayablePaymentsAsync(expenseId: id)).Count > 0
                    || (await _maintenanceRepository.GetAllMaintenancesAsync(expenseId: id)).Count > 0
                    || (await _accountPayableRepository.GetAllAccountPayablesAsync(expenseId: id)).Count > 0;
                if (linked)
                {
                    context.AddFailure("No se puede modificar: viene de un pago de cuenta por pagar o de un mantenimiento. Edítalo desde allí.");
                }
            });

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
