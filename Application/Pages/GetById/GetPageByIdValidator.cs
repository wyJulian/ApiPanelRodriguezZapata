using FluentValidation;

namespace Application.Pages.GetById
{
    public class GetPageByIdValidator : AbstractValidator<GetPageByIdQuery>
    {
        public GetPageByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
