using FluentValidation;

namespace Application.AccountsPayable.GetById
{
    public class GetAccountPayableByIdValidator : AbstractValidator<GetAccountPayableByIdQuery>
    {
        public GetAccountPayableByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
