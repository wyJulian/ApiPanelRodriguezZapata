using Domain.BillingStatements;
using Domain.Invoices;
using Domain.Trips;
using Domain.Worksites;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Clients.Delete
{
    public class DeleteClientValidator : AbstractValidator<DeleteClientCommand>
    {
        private readonly IWorksiteRepository _worksiteRepository;
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementRepository _billingStatementRepository;
        private readonly IInvoiceRepository _invoiceRepository;

        public DeleteClientValidator(IWorksiteRepository worksiteRepository, ITripRepository tripRepository, IBillingStatementRepository billingStatementRepository, IInvoiceRepository invoiceRepository)
        {
            _worksiteRepository = worksiteRepository;
            _tripRepository = tripRepository;
            _billingStatementRepository = billingStatementRepository;
            _invoiceRepository = invoiceRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _worksiteRepository.CountByClientIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (obras: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _tripRepository.CountByClientIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (viajes: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _billingStatementRepository.CountByClientIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (relaciones: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await _invoiceRepository.CountByClientIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (facturas: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });
        }
    }
}
