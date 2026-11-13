using Domain.RolePermissions;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Pages.Delete
{
    public class DeletePageValidator : AbstractValidator<DeletePageCommand>
    {
        public DeletePageValidator(IRolePermissionRepository rolePermissionRepository)
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Page ID must be greater than 0.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var total = await rolePermissionRepository.CountByPageIdAsync(id);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Cannot delete: it has {total} associated RolePermission record(s) (PageId).") { ErrorCode = "RELATED_RECORDS" });
                }
            });
        }
    }
}
