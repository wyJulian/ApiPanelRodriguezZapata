using FluentValidation;

namespace Application.Expenses.Delete
{
    public class DeleteExpenseValidator : AbstractValidator<DeleteExpenseCommand>
    {


        public DeleteExpenseValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
