using Domain.BillingStatements;
using Domain.Invoices;
using Domain.Trips;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System.Transactions;

namespace Application.Invoices.Issue
{
    public class IssueInvoiceHandler : IRequestHandler<IssueInvoiceCommand, InvoiceDTO>
    {
        private readonly IInvoiceRepository _repository;
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementRepository _billingStatementRepository;
        private readonly IValidator<IssueInvoiceCommand> _validator;

        public IssueInvoiceHandler(IInvoiceRepository repository, ITripRepository tripRepository, IBillingStatementRepository billingStatementRepository, IValidator<IssueInvoiceCommand> validator)
        {
            _repository = repository;
            _tripRepository = tripRepository;
            _billingStatementRepository = billingStatementRepository;
            _validator = validator;
        }

        public async Task<InvoiceDTO> Handle(IssueInvoiceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var trips = new List<Trip>();
            foreach (var id in request.BillingStatementIds.Distinct())
            {
                trips.AddRange(await _tripRepository.GetAllTripsAsync(billingStatementId: id));
            }

            foreach (var id in request.TripIds.Distinct())
            {
                trips.Add((await _tripRepository.GetTripByIdAsync(id))!);
            }

            var amount = trips.Sum(x => x.Total);
            if (amount <= 0)
            {
                throw new ValidationException(new[] { new ValidationFailure("Amount", "The selected records have no Trips to invoice.") });
            }

            var created = await _repository.AddInvoiceAsync(new Invoice
            {
                Number = request.Number,
                ClientId = request.ClientId,
                IssueDate = request.IssueDate,
                Amount = amount,
                Status = "pending",
                CreatedDate = DateTime.UtcNow
            });

            foreach (var trip in trips)
            {
                trip.InvoiceId = created.Id;
                trip.ModifiedDate = DateTime.UtcNow;
                await _tripRepository.UpdateTripAsync(trip);
            }

            foreach (var id in request.BillingStatementIds.Distinct())
            {
                var statement = (await _billingStatementRepository.GetBillingStatementByIdAsync(id))!;
                statement.InvoiceId = created.Id;
                statement.ModifiedDate = DateTime.UtcNow;
                await _billingStatementRepository.UpdateBillingStatementAsync(statement);
            }

            scope.Complete();
            return new InvoiceDTO
            {
                Id = created.Id,
                Number = created.Number,
                ClientId = created.ClientId,
                IssueDate = created.IssueDate,
                Amount = created.Amount,
                Status = created.Status,
                PaidDate = created.PaidDate,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate,
                HasPdf = created.PdfPath != null,
                PdfName = created.PdfName
            };
        }
    }
}
