using Domain.Companies;
using FluentValidation;

namespace Application.Companies.Update
{
    public class UpdateCompanyValidator : AbstractValidator<UpdateCompanyCommand>
    {


        public UpdateCompanyValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Company ID must be greater than 0.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(200);

            RuleFor(x => x.TaxId)
                .MaximumLength(30);

            RuleFor(x => x.Address)
                .MaximumLength(200);

            RuleFor(x => x.City)
                .MaximumLength(100);

            RuleFor(x => x.Phones)
                .MaximumLength(100);

            RuleFor(x => x.Email)
                .MaximumLength(150);

            RuleFor(x => x.Logo);
        }
    }
}
