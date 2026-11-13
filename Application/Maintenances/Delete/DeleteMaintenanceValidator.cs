using FluentValidation;

namespace Application.Maintenances.Delete
{
    public class DeleteMaintenanceValidator : AbstractValidator<DeleteMaintenanceCommand>
    {


        public DeleteMaintenanceValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Maintenance ID must be greater than 0.");

        }
    }
}
