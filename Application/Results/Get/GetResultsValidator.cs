using FluentValidation;

namespace Application.Results.Get
{
    public class GetResultsValidator : AbstractValidator<GetResultsQuery>
    {
        public GetResultsValidator()
        {
            RuleFor(x => x.Year)
                .InclusiveBetween(2000, 2100)
                .When(x => x.Year != null);

            RuleFor(x => x.Month)
                .Matches(@"^\d{4}-(0[1-9]|1[0-2])$")
                .When(x => !string.IsNullOrWhiteSpace(x.Month))
                .WithMessage("Month must use the format yyyy-MM.");

            RuleFor(x => x.Month)
                .Must((query, month) => month!.StartsWith(query.Year + "-"))
                .When(x => !string.IsNullOrWhiteSpace(x.Month) && x.Year != null)
                .WithMessage("Month must belong to the requested year.");
        }
    }
}
