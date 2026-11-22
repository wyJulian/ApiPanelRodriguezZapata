using FluentValidation;

namespace Application.Companies.Delete
{
    public class DeleteCompanyValidator : AbstractValidator<DeleteCompanyCommand>
    {


        public DeleteCompanyValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
