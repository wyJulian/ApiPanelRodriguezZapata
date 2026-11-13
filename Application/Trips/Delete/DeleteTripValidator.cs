using Domain.Trips;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Trips.Delete
{
    public class DeleteTripValidator : AbstractValidator<DeleteTripCommand>
    {
        private readonly ITripRepository _repository;

        public DeleteTripValidator(ITripRepository repository)
        {
            _repository = repository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Trip ID must be greater than 0.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetTripByIdAsync(id);
                if (current != null && (current.BillingStatementId.HasValue || current.InvoiceId.HasValue))
                {
                    context.AddFailure(new ValidationFailure("Id", "Cannot delete: this Trip is already linked (BillingStatementId / InvoiceId).") { ErrorCode = "RELATED_RECORDS" });
                }
            });

        }
    }
}
