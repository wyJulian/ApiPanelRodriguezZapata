using FluentValidation;

namespace Application.Companies.Delete
{
    public class DeleteCompanyValidator : AbstractValidator<DeleteCompanyCommand>
    {


        public DeleteCompanyValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Company ID must be greater than 0.");

        }
    }
}
