using Domain.Pages;
using Domain.Roles;
using FluentValidation;

namespace Application.Roles.SetPages
{
    public class SetRolePagesValidator : AbstractValidator<SetRolePagesCommand>
    {
        public SetRolePagesValidator(IRoleRepository repository, IPageRepository pageRepository)
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await repository.GetRoleByIdAsync(id);
                if (current != null && current.IsSystem)
                {
                    context.AddFailure("El rol Administrador ya tiene acceso a todas las páginas.");
                }
            });

            RuleForEach(x => x.PageIds)
                .MustAsync(async (id, ct) => await pageRepository.GetPageByIdAsync(id) != null)
                .WithMessage("No se encontró la página (código {PropertyValue}).");
        }
    }
}
