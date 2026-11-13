using Domain.Trucks;
using FluentValidation;
using MediatR;

namespace Application.Trucks.GetById
{
    public class GetTruckByIdHandler : IRequestHandler<GetTruckByIdQuery, TruckDTO?>
    {
        private readonly ITruckRepository _repository;
        private readonly IValidator<GetTruckByIdQuery> _validator;

        public GetTruckByIdHandler(ITruckRepository repository, IValidator<GetTruckByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<TruckDTO?> Handle(GetTruckByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetTruckByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            return new TruckDTO
            {
                Id = entity.Id,
                LicensePlate = entity.LicensePlate,
                BedCapacityM3 = entity.BedCapacityM3,
                IsActive = entity.IsActive,
                Brand = entity.Brand,
                Line = entity.Line,
                Model = entity.Model,
                Color = entity.Color,
                ServiceType = entity.ServiceType,
                FuelType = entity.FuelType,
                Axles = entity.Axles,
                PayloadTons = entity.PayloadTons,
                Engine = entity.Engine,
                Chassis = entity.Chassis,
                SerialNumber = entity.SerialNumber,
                EngineDisplacement = entity.EngineDisplacement,
                TransitLicense = entity.TransitLicense,
                Gps = entity.Gps,
                Owner = entity.Owner,
                OwnerIdNumber = entity.OwnerIdNumber,
                AffiliatedCompany = entity.AffiliatedCompany,
                OwnerPhone = entity.OwnerPhone,
                CurrentKm = entity.CurrentKm,
                TiresCheckedDate = entity.TiresCheckedDate,
                DriverName = entity.DriverName,
                DriverIdNumber = entity.DriverIdNumber,
                DriverLicense = entity.DriverLicense,
                DriverLicenseCategory = entity.DriverLicenseCategory,
                DriverPhone = entity.DriverPhone,
                DriverEmergencyContact = entity.DriverEmergencyContact,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
