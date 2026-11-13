using Domain.Trucks;
using FluentValidation;

namespace Application.Trucks.Update
{
    public class UpdateTruckValidator : AbstractValidator<UpdateTruckCommand>
    {
        private readonly ITruckRepository _repository;

        public UpdateTruckValidator(ITruckRepository repository)
        {
            _repository = repository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Truck ID must be greater than 0.");

            RuleFor(x => x.LicensePlate)
                .NotEmpty()
                .MaximumLength(10)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByLicensePlateAsync(v, cmd.Id))
                .WithMessage(x => $"A Truck with LicensePlate '{x.LicensePlate}' already exists.");

            RuleFor(x => x.BedCapacityM3)
                .GreaterThan(0);

            RuleFor(x => x.Brand)
                .MaximumLength(50);

            RuleFor(x => x.Line)
                .MaximumLength(50);

            RuleFor(x => x.Model)
                .MaximumLength(50);

            RuleFor(x => x.Color)
                .MaximumLength(50);

            RuleFor(x => x.ServiceType)
                .MaximumLength(50);

            RuleFor(x => x.FuelType)
                .MaximumLength(30);

            RuleFor(x => x.Axles)
                .MaximumLength(10);

            RuleFor(x => x.Axles)
                .Must(v => new[] { "4x2", "6x4" }.Contains(v))
                .WithMessage("Axles must be one of: 4x2, 6x4.")
                .When(x => !string.IsNullOrEmpty(x.Axles));

            RuleFor(x => x.PayloadTons)
                .GreaterThanOrEqualTo(0)
                .When(x => x.PayloadTons.HasValue);

            RuleFor(x => x.Engine)
                .MaximumLength(50);

            RuleFor(x => x.Chassis)
                .MaximumLength(50);

            RuleFor(x => x.SerialNumber)
                .MaximumLength(50);

            RuleFor(x => x.EngineDisplacement)
                .MaximumLength(30);

            RuleFor(x => x.TransitLicense)
                .MaximumLength(50);

            RuleFor(x => x.Gps)
                .MaximumLength(50);

            RuleFor(x => x.Owner)
                .MaximumLength(150);

            RuleFor(x => x.OwnerIdNumber)
                .MaximumLength(30);

            RuleFor(x => x.AffiliatedCompany)
                .MaximumLength(150);

            RuleFor(x => x.OwnerPhone)
                .MaximumLength(30);

            RuleFor(x => x.CurrentKm)
                .GreaterThanOrEqualTo(0)
                .When(x => x.CurrentKm.HasValue);

            RuleFor(x => x.DriverName)
                .MaximumLength(150);

            RuleFor(x => x.DriverIdNumber)
                .MaximumLength(30);

            RuleFor(x => x.DriverLicense)
                .MaximumLength(30);

            RuleFor(x => x.DriverLicenseCategory)
                .MaximumLength(10);

            RuleFor(x => x.DriverPhone)
                .MaximumLength(30);

            RuleFor(x => x.DriverEmergencyContact)
                .MaximumLength(30);
        }
    }
}
