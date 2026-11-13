using FluentValidation;

namespace Application.Expenses.Delete
{
    public class DeleteExpenseValidator : AbstractValidator<DeleteExpenseCommand>
    {


        public DeleteExpenseValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Expense ID must be greater than 0.");

        }
    }
}
