using FluentValidation;

namespace Application.Incidents.Delete
{
    public class DeleteIncidentValidator : AbstractValidator<DeleteIncidentCommand>
    {


        public DeleteIncidentValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Incident ID must be greater than 0.");

        }
    }
}
