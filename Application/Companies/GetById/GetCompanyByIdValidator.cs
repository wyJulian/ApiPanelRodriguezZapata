using FluentValidation;

namespace Application.Companies.GetById
{
    public class GetCompanyByIdValidator : AbstractValidator<GetCompanyByIdQuery>
    {
        public GetCompanyByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
