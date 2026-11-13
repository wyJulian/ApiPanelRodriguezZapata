using FluentValidation;

namespace Application.Roles.GetById
{
    public class GetRoleByIdValidator : AbstractValidator<GetRoleByIdQuery>
    {
        public GetRoleByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Role ID must be greater than 0.");
        }
    }
}
