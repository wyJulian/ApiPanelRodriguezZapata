using Domain.Companies;
using FluentValidation;

namespace Application.Companies.Create
{
    public class CreateCompanyValidator : AbstractValidator<CreateCompanyCommand>
    {


        public CreateCompanyValidator()
        {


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
                .MaximumLength(150)
                .EmailAddress().WithMessage("The email is not valid.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.Logo);
        }
    }
}
