using FluentValidation;

namespace Application.AccountsPayable.GetById
{
    public class GetAccountPayableByIdValidator : AbstractValidator<GetAccountPayableByIdQuery>
    {
        public GetAccountPayableByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("AccountPayable ID must be greater than 0.");
        }
    }
}
