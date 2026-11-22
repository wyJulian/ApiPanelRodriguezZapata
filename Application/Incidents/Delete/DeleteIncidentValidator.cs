using FluentValidation;

namespace Application.Incidents.Delete
{
    public class DeleteIncidentValidator : AbstractValidator<DeleteIncidentCommand>
    {


        public DeleteIncidentValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
