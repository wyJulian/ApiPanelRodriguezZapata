using Domain.BillingStatements;
using Domain.BillingStatementWorksites;
using Domain.Trips;
using FluentValidation;
using MediatR;
using System.Transactions;

namespace Application.BillingStatements.Recompose
{
    public class RecomposeBillingStatementHandler : IRequestHandler<RecomposeBillingStatementCommand, BillingStatementDTO?>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly ITripRepository _tripRepository;
        private readonly ITripCalculator _calculator;
        private readonly IBillingStatementWorksiteRepository _billingStatementWorksiteRepository;
        private readonly IValidator<RecomposeBillingStatementCommand> _validator;

        public RecomposeBillingStatementHandler(IBillingStatementRepository repository, ITripRepository tripRepository, ITripCalculator calculator, IBillingStatementWorksiteRepository billingStatementWorksiteRepository, IValidator<RecomposeBillingStatementCommand> validator)
        {
            _repository = repository;
            _tripRepository = tripRepository;
            _calculator = calculator;
            _billingStatementWorksiteRepository = billingStatementWorksiteRepository;
            _validator = validator;
        }

        public async Task<BillingStatementDTO?> Handle(RecomposeBillingStatementCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetBillingStatementByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var current = await _tripRepository.GetAllTripsAsync(billingStatementId: entity.Id);
            var keptIds = request.Trips.Where(t => t.Id.HasValue).Select(t => t.Id!.Value).ToHashSet();

            foreach (var removed in current.Where(t => !keptIds.Contains(t.Id)))
            {
                await _tripRepository.DeleteTripAsync(removed.Id);
            }

            foreach (var trip in request.Trips)
            {
                var calculation = await _calculator.CalculateAsync(trip.WorksiteId!.Value, trip.Material, trip.Unit, trip.Quantity, trip.Km, trip.PricePerM3, trip.TripValue);
                var existing = trip.Id.HasValue ? current.First(t => t.Id == trip.Id.Value) : null;
                var target = existing ?? new Trip
                {
                    ClientId = entity.ClientId,
                    BillingStatementId = entity.Id,
                    Type = trip.Type,
                    Material = trip.Material,
                    CreatedDate = DateTime.UtcNow
                };

                target.Date = trip.Date;
                target.TruckId = trip.TruckId;
                target.WorksiteId = trip.WorksiteId;
                target.Type = trip.Type;
                target.ReceiptNumber = trip.ReceiptNumber;
                target.DispatchNote = trip.DispatchNote;
                target.Material = trip.Material;
                target.Unit = trip.Unit;
                target.Quantity = trip.Quantity;
                target.Km = trip.Km;
                target.VolumeM3 = calculation.VolumeM3;
                target.PricePerM3 = calculation.PricePerM3;
                target.TripValue = calculation.TripValue;
                target.IsManualPrice = calculation.IsManualPrice;

                if (existing == null)
                {
                    await _tripRepository.AddTripAsync(target);
                }
                else
                {
                    target.ModifiedDate = DateTime.UtcNow;
                    await _tripRepository.UpdateTripAsync(target);
                }
            }

            await _billingStatementWorksiteRepository.DeleteByBillingStatementIdAsync(entity.Id);
            foreach (var worksiteId in request.Trips.Where(x => x.WorksiteId.HasValue).Select(x => x.WorksiteId!.Value).Distinct())
            {
                await _billingStatementWorksiteRepository.AddBillingStatementWorksiteAsync(new BillingStatementWorksite
                {
                    BillingStatementId = entity.Id,
                    WorksiteId = worksiteId,
                    CreatedDate = DateTime.UtcNow
                });
            }

            entity.Date = request.Date;
            entity.ModifiedDate = DateTime.UtcNow;
            var updated = await _repository.UpdateBillingStatementAsync(entity);

            scope.Complete();

            return new BillingStatementDTO
            {
                Id = updated.Id,
                Number = updated.Number,
                ClientId = updated.ClientId,
                Date = updated.Date,
                InvoiceId = updated.InvoiceId,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate,
                HasPdf = updated.PdfPath != null,
                PdfName = updated.PdfName
            };
        }
    }
}
