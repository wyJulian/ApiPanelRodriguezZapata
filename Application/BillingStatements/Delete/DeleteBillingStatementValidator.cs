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

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatement ID must be greater than 0.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetBillingStatementByIdAsync(id);
                if (current != null && (current.InvoiceId.HasValue))
                {
                    context.AddFailure(new ValidationFailure("Id", "Cannot delete: this BillingStatement is already linked (InvoiceId).") { ErrorCode = "RELATED_RECORDS" });
                }
            });

        }
    }
}
