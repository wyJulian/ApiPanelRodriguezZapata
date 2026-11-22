using FluentValidation;

namespace Application.Expenses.GetById
{
    public class GetExpenseByIdValidator : AbstractValidator<GetExpenseByIdQuery>
    {
        public GetExpenseByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
