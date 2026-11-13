using FluentValidation;

namespace Application.Pages.Update
{
    public class UpdatePageValidator : AbstractValidator<UpdatePageCommand>
    {
        public UpdatePageValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Page ID must be greater than 0.");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Description).MaximumLength(300);
        }
    }
}
