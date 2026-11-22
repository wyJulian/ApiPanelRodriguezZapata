using Domain.BillingStatements;
using FluentValidation;
using FluentValidation.Results;

namespace Application.BillingStatements.Delete
{
    public class DeleteBillingStatementValidator : AbstractValidator<DeleteBillingStatementCommand>
    {
        private readonly IBillingStatementRepository _repository;

        public DeleteBillingStatementValidator(IBillingStatementRepository repository)
        {
            _repository = repository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetBillingStatementByIdAsync(id);
                if (current != null && (current.InvoiceId.HasValue))
                {
                    context.AddFailure(new ValidationFailure("Id", "Ya está ligado a una relación o factura. Quita primero la factura o la relación.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

        }
    }
}
