using FluentValidation;

namespace Application.Companies.GetById
{
    public class GetCompanyByIdValidator : AbstractValidator<GetCompanyByIdQuery>
    {
        public GetCompanyByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Company ID must be greater than 0.");
        }
    }
}
