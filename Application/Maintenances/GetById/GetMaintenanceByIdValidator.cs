using FluentValidation;

namespace Application.Maintenances.GetById
{
    public class GetMaintenanceByIdValidator : AbstractValidator<GetMaintenanceByIdQuery>
    {
        public GetMaintenanceByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Maintenance ID must be greater than 0.");
        }
    }
}
