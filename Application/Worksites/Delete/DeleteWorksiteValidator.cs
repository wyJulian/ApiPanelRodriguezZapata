using Domain.AccountsPayable;
using Domain.BillingStatements;
using Domain.Expenses;
using Domain.Trips;
using FluentValidation;
using FluentValidation.Results;
using Domain.BillingStatementWorksites;
using Domain.Worksites;

namespace Application.Worksites.Delete
{
    public class DeleteWorksiteValidator : AbstractValidator<DeleteWorksiteCommand>
    {
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementWorksiteRepository _billingStatementWorksiteRepository;
        private readonly IExpenseRepository _expenseRepository;
        private readonly IAccountPayableRepository _accountPayableRepository;

        public DeleteWorksiteValidator(ITripRepository tripRepository, IBillingStatementWorksiteRepository billingStatementWorksiteRepository, IExpenseRepository expenseRepository, IAccountPayableRepository accountPayableRepository)
        {
            _tripRepository = tripRepository;
            _billingStatementWorksiteRepository = billingStatementWorksiteRepository;
            _expenseRepository = expenseRepository;
            _accountPayableRepository = accountPayableRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _tripRepository.CountByWorksiteIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (viajes: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _billingStatementWorksiteRepository.CountByWorksiteIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (obras ligadas a relaciones: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _expenseRepository.CountByWorksiteIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (gastos: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _accountPayableRepository.CountByWorksiteIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (cuentas por pagar: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });
        }
    }
}
