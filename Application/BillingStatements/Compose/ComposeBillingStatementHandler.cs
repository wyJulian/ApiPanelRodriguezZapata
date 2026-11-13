using Domain.BillingStatements;
using Domain.Trips;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.BillingStatementWorksites;

namespace Application.BillingStatements.Compose
{
    public class ComposeBillingStatementHandler : IRequestHandler<ComposeBillingStatementCommand, BillingStatementDTO>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly ITripRepository _tripRepository;
        private readonly IBillingStatementWorksiteRepository _billingStatementWorksiteRepository;
        private readonly IValidator<ComposeBillingStatementCommand> _validator;

        public ComposeBillingStatementHandler(IBillingStatementRepository repository, ITripRepository tripRepository, IBillingStatementWorksiteRepository billingStatementWorksiteRepository, IValidator<ComposeBillingStatementCommand> validator)
        {
            _repository = repository;
            _tripRepository = tripRepository;
            _billingStatementWorksiteRepository = billingStatementWorksiteRepository;
            _validator = validator;
        }

        public async Task<BillingStatementDTO> Handle(ComposeBillingStatementCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var number = (await _repository.GetAllBillingStatementsAsync(request.ClientId)).Select(x => x.Number).DefaultIfEmpty(0).Max() + 1;

            var created = await _repository.AddBillingStatementAsync(new BillingStatement
            {
                Number = number,
                ClientId = request.ClientId,
                Date = request.Date,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                CreatedDate = DateTime.UtcNow
            });

            foreach (var trip in request.Trips)
            {
                await _tripRepository.AddTripAsync(new Trip
                {
                    Date = trip.Date,
                    TruckId = trip.TruckId,
                    ClientId = request.ClientId,
                    WorksiteId = trip.WorksiteId,
                    BillingStatementId = created.Id,
                    Type = trip.Type,
                    ReceiptNumber = trip.ReceiptNumber,
                    DispatchNote = trip.DispatchNote,
                    Material = trip.Material,
                    VolumeM3 = trip.VolumeM3,
                    PricePerM3 = trip.PricePerM3,
                    IsManualPrice = trip.IsManualPrice,
                    CreatedDate = DateTime.UtcNow
                });
            }

            foreach (var worksiteId in request.Trips.Where(x => x.WorksiteId.HasValue).Select(x => x.WorksiteId!.Value).Distinct())
            {
                await _billingStatementWorksiteRepository.AddBillingStatementWorksiteAsync(new BillingStatementWorksite
                {
                    BillingStatementId = created.Id,
                    WorksiteId = worksiteId,
                    CreatedDate = DateTime.UtcNow
                });
            }

            scope.Complete();
            return new BillingStatementDTO
            {
                Id = created.Id,
                Number = created.Number,
                ClientId = created.ClientId,
                Date = created.Date,
                FromDate = created.FromDate,
                ToDate = created.ToDate,
                InvoiceId = created.InvoiceId,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate,
                HasPdf = created.PdfPath != null,
                PdfName = created.PdfName
            };
        }
    }
}
