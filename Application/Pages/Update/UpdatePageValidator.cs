using FluentValidation;

namespace Application.Pages.Update
{
    public class UpdatePageValidator : AbstractValidator<UpdatePageCommand>
    {
        public UpdatePageValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(300);
        }
    }
}
