using FluentValidation;
using Domain.Worksites;

namespace Application.Worksites.GetById
{
    public class GetWorksiteByIdValidator : AbstractValidator<GetWorksiteByIdQuery>
    {
        public GetWorksiteByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Worksite ID must be greater than 0.");
        }
    }
}
