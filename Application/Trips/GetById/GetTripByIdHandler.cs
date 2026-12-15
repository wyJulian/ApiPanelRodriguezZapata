using Domain.Trips;
using FluentValidation;
using MediatR;

namespace Application.Trips.GetById
{
    public class GetTripByIdHandler : IRequestHandler<GetTripByIdQuery, TripDTO?>
    {
        private readonly ITripRepository _repository;
        private readonly IValidator<GetTripByIdQuery> _validator;

        public GetTripByIdHandler(ITripRepository repository, IValidator<GetTripByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TripDTO?> Handle(GetTripByIdQuery request, CancellationToken cancellationToken)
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

            return new TripDTO
            {
                Id = entity.Id,
                Date = entity.Date,
                TruckId = entity.TruckId,
                ClientId = entity.ClientId,
                WorksiteId = entity.WorksiteId,
                BillingStatementId = entity.BillingStatementId,
                InvoiceId = entity.InvoiceId,
                Type = entity.Type,
                ReceiptNumber = entity.ReceiptNumber,
                DispatchNote = entity.DispatchNote,
                Material = entity.Material,
                Unit = entity.Unit,
                Quantity = entity.Quantity,
                Km = entity.Km,
                VolumeM3 = entity.VolumeM3,
                PricePerM3 = entity.PricePerM3,
                TripValue = entity.TripValue,
                IsManualPrice = entity.IsManualPrice,
                Total = entity.Total,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
