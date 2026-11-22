using FluentValidation;

namespace Application.AccountsPayable.Delete
{
    public class DeleteAccountPayableValidator : AbstractValidator<DeleteAccountPayableCommand>
    {


        public DeleteAccountPayableValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
