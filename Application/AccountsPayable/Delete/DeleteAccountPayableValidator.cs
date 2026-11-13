using FluentValidation;

namespace Application.AccountsPayable.Delete
{
    public class DeleteAccountPayableValidator : AbstractValidator<DeleteAccountPayableCommand>
    {


        public DeleteAccountPayableValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("AccountPayable ID must be greater than 0.");

        }
    }
}
