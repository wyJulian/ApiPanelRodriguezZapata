using FluentValidation;

namespace Application.Search.Get
{
    public class SearchValidator : AbstractValidator<SearchQuery>
    {
        public SearchValidator()
        {
            RuleFor(x => x.Q)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
