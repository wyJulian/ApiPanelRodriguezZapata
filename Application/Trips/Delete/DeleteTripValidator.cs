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

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetTripByIdAsync(id);
                if (current != null && (current.BillingStatementId.HasValue || current.InvoiceId.HasValue))
                {
                    context.AddFailure(new ValidationFailure("Id", "Ya está ligado a una relación o factura. Quita primero la factura o la relación.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

        }
    }
}
