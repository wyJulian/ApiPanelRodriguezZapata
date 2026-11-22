using FluentValidation;

namespace Application.Dashboard.Get
{
    public class GetDashboardValidator : AbstractValidator<GetDashboardQuery>
    {
        public GetDashboardValidator()
        {
            RuleFor(x => x.Month)
                .Matches(@"^\d{4}-(0[1-9]|1[0-2])$")
                .When(x => !string.IsNullOrWhiteSpace(x.Month))
                .WithMessage("El mes debe tener el formato aaaa-MM.");
        }
    }
}
