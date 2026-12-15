using Domain.Trips;
using FluentValidation;
using MediatR;

namespace Application.Trips.Update
{
    public class UpdateTripHandler : IRequestHandler<UpdateTripCommand, TripDTO?>
    {
        private readonly ITripRepository _repository;
        private readonly ITripCalculator _calculator;
        private readonly IValidator<UpdateTripCommand> _validator;

        public UpdateTripHandler(ITripRepository repository, ITripCalculator calculator, IValidator<UpdateTripCommand> validator)
        {
            _repository = repository;
            _calculator = calculator;
            _validator = validator;
        }

        public async Task<TripDTO?> Handle(UpdateTripCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetTripByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            var calculation = await _calculator.CalculateAsync(request.WorksiteId!.Value, request.Material, request.Unit, request.Quantity, request.Km, request.PricePerM3, request.TripValue);

            entity.Date = request.Date;
            entity.TruckId = request.TruckId;
            entity.ClientId = request.ClientId;
            entity.WorksiteId = request.WorksiteId;
            entity.BillingStatementId = request.BillingStatementId;
            entity.InvoiceId = request.InvoiceId;
            entity.Type = request.Type;
            entity.ReceiptNumber = request.ReceiptNumber;
            entity.DispatchNote = request.DispatchNote;
            entity.Material = request.Material;
            entity.Unit = request.Unit;
            entity.Quantity = request.Quantity;
            entity.Km = request.Km;
            entity.VolumeM3 = calculation.VolumeM3;
            entity.PricePerM3 = calculation.PricePerM3;
            entity.TripValue = calculation.TripValue;
            entity.IsManualPrice = calculation.IsManualPrice;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateTripAsync(entity);
            return new TripDTO
            {
                Id = updated.Id,
                Date = updated.Date,
                TruckId = updated.TruckId,
                ClientId = updated.ClientId,
                WorksiteId = updated.WorksiteId,
                BillingStatementId = updated.BillingStatementId,
                InvoiceId = updated.InvoiceId,
                Type = updated.Type,
                ReceiptNumber = updated.ReceiptNumber,
                DispatchNote = updated.DispatchNote,
                Material = updated.Material,
                Unit = updated.Unit,
                Quantity = updated.Quantity,
                Km = updated.Km,
                VolumeM3 = updated.VolumeM3,
                PricePerM3 = updated.PricePerM3,
                TripValue = updated.TripValue,
                IsManualPrice = updated.IsManualPrice,
                Total = updated.Total,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate
            };
        }
    }
}
