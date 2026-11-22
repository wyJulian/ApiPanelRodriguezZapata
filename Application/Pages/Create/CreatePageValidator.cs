using Domain.Pages;
using FluentValidation;

namespace Application.Pages.Create
{
    public class CreatePageValidator : AbstractValidator<CreatePageCommand>
    {
        public CreatePageValidator(IPageRepository repository)
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);

            RuleFor(x => x.Route)
                .NotEmpty()
                .MaximumLength(100)
                .Matches("^[a-z0-9]+(-[a-z0-9]+)*$").WithMessage("La ruta solo puede tener minúsculas, números y guiones.")
                .MustAsync(async (value, ct) => !await repository.ExistsByRouteAsync(value))
                .WithMessage(x => $"Ya existe una página con la ruta '{x.Route}'.");

            RuleFor(x => x.Description).MaximumLength(300);
        }
    }
}
