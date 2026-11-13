using Domain.AccountsPayable;
using FluentValidation;

namespace Application.AccountsPayable.Pay
{
    public class PayAccountPayableValidator : AbstractValidator<PayAccountPayableCommand>
    {
        private readonly IAccountPayableRepository _repository;

        public PayAccountPayableValidator(IAccountPayableRepository repository)
        {
            _repository = repository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("AccountPayable ID must be greater than 0.");

            RuleFor(x => x.PaidDate)
                .NotEqual(default(DateOnly))
                .WithMessage("PaidDate is required.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var current = await _repository.GetAccountPayableByIdAsync(id);
                if (current != null && current.Status == "paid")
                {
                    context.AddFailure("The AccountPayable is already paid.");
                }
            });
        }
    }
}
