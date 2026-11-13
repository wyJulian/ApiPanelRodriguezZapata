using FluentValidation;

namespace Application.Expenses.GetById
{
    public class GetExpenseByIdValidator : AbstractValidator<GetExpenseByIdQuery>
    {
        public GetExpenseByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Expense ID must be greater than 0.");
        }
    }
}
