using FluentValidation;

namespace Application.MonthlyOperations.GetById
{
    public class GetMonthlyOperationByIdValidator : AbstractValidator<GetMonthlyOperationByIdQuery>
    {
        public GetMonthlyOperationByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");
        }
    }
}
