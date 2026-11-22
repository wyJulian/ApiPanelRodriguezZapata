using Domain.RolePermissions;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Pages.Delete
{
    public class DeletePageValidator : AbstractValidator<DeletePageCommand>
    {
        public DeletePageValidator(IRolePermissionRepository rolePermissionRepository)
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await rolePermissionRepository.CountByPageIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (roles con acceso a la página: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });
        }
    }
}
