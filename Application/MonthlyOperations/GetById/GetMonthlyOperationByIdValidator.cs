using FluentValidation;

namespace Application.MonthlyOperations.GetById
{
    public class GetMonthlyOperationByIdValidator : AbstractValidator<GetMonthlyOperationByIdQuery>
    {
        public GetMonthlyOperationByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("MonthlyOperation ID must be greater than 0.");
        }
    }
}
