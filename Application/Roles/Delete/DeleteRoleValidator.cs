using Domain.Roles;
using Domain.UserRoles;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Roles.Delete
{
    public class DeleteRoleValidator : AbstractValidator<DeleteRoleCommand>
    {
        public DeleteRoleValidator(IRoleRepository repository, IUserRoleRepository userRoleRepository)
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await repository.GetRoleByIdAsync(id);
                if (current != null && current.IsSystem)
                {
                    context.AddFailure(new ValidationFailure("Id", "No se puede eliminar: el rol Administrador está protegido.") { ErrorCode = "PROTECTED_RECORD" });
                    return;
                }

                var total = await userRoleRepository.CountByRoleIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (cuentas con este rol: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });
        }
    }
}
