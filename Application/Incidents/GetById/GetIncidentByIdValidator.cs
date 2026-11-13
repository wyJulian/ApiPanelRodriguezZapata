using FluentValidation;

namespace Application.Incidents.GetById
{
    public class GetIncidentByIdValidator : AbstractValidator<GetIncidentByIdQuery>
    {
        public GetIncidentByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Incident ID must be greater than 0.");
        }
    }
}
