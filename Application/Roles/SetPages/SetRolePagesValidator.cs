using Domain.Pages;
using Domain.Roles;
using FluentValidation;

namespace Application.Roles.SetPages
{
    public class SetRolePagesValidator : AbstractValidator<SetRolePagesCommand>
    {
        public SetRolePagesValidator(IRoleRepository repository, IPageRepository pageRepository)
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Role ID must be greater than 0.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await repository.GetRoleByIdAsync(id);
                if (current != null && current.IsSystem)
                {
                    context.AddFailure("The Administrator role already has access to every page.");
                }
            });

            RuleForEach(x => x.PageIds)
                .MustAsync(async (id, ct) => await pageRepository.GetPageByIdAsync(id) != null)
                .WithMessage("The Page record {PropertyValue} does not exist.");
        }
    }
}
