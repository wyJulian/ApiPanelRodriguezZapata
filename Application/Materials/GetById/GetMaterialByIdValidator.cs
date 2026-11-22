using FluentValidation;

namespace Application.Materials.GetById
{
    public class GetMaterialByIdValidator : AbstractValidator<GetMaterialByIdQuery>
    {
        public GetMaterialByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
