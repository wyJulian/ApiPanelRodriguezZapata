using FluentValidation;

namespace Application.MonthlyOperations.Delete
{
    public class DeleteMonthlyOperationValidator : AbstractValidator<DeleteMonthlyOperationCommand>
    {


        public DeleteMonthlyOperationValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

        }
    }
}
