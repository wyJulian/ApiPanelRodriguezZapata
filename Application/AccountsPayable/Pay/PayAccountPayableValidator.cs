using Domain.AccountPayablePayments;
using Domain.AccountsPayable;
using FluentValidation;

namespace Application.AccountsPayable.Pay
{
    public class PayAccountPayableValidator : AbstractValidator<PayAccountPayableCommand>
    {
        private readonly IAccountPayableRepository _repository;
        private readonly IAccountPayablePaymentRepository _paymentRepository;

        public PayAccountPayableValidator(IAccountPayableRepository repository, IAccountPayablePaymentRepository paymentRepository)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("AccountPayable ID must be greater than 0.");

            RuleFor(x => x.PaidDate)
                .NotEqual(default(DateOnly))
                .WithMessage("PaidDate is required.");

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .When(x => x.Amount.HasValue)
                .WithMessage("Amount must be greater than 0.");

            RuleFor(x => x).CustomAsync(async (command, context, ct) =>
            {
                var current = await _repository.GetAccountPayableByIdAsync(command.Id);
                if (current == null)
                {
                    return;
                }

                if (current.Status == "paid")
                {
                    context.AddFailure("The AccountPayable is already paid.");
                    return;
                }

                if (command.Amount.HasValue)
                {
                    var pending = current.Amount - await _paymentRepository.SumByAccountPayableIdAsync(current.Id);
                    if (command.Amount.Value > pending)
                    {
                        context.AddFailure("Amount", "The Amount exceeds the pending balance.");
                    }
                }
            });
        }
    }
}
