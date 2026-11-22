using Domain.Companies;
using FluentValidation;

namespace Application.Companies.Update
{
    public class UpdateCompanyValidator : AbstractValidator<UpdateCompanyCommand>
    {


        public UpdateCompanyValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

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
                .EmailAddress().WithMessage("El correo no es válido.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.Logo);
        }
    }
}
