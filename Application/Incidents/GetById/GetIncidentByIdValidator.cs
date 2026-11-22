using FluentValidation;

namespace Application.Incidents.GetById
{
    public class GetIncidentByIdValidator : AbstractValidator<GetIncidentByIdQuery>
    {
        public GetIncidentByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
