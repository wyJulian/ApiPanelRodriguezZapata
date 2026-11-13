using Domain.BillingStatements;
using FluentValidation;

namespace Application.BillingStatements.Merge
{
    public class MergeBillingStatementValidator : AbstractValidator<MergeBillingStatementCommand>
    {
        private readonly IBillingStatementRepository _repository;

        public MergeBillingStatementValidator(IBillingStatementRepository repository)
        {
            _repository = repository;

            RuleFor(x => x.TargetId)
                .GreaterThan(0)
                .WithMessage("TargetId must be greater than 0.");

            RuleFor(x => x.SourceIds)
                .NotEmpty()
                .WithMessage("Select at least one BillingStatement to merge into the target.");

            RuleFor(x => x.SourceIds)
                .Must((command, ids) => ids.Distinct().Count() == ids.Count && !ids.Contains(command.TargetId))
                .WithMessage("The SourceIds must be distinct and must not include the target.");

            RuleFor(x => x).CustomAsync(async (command, context, ct) =>
            {
                var target = await _repository.GetBillingStatementByIdAsync(command.TargetId);
                if (target == null)
                {
                    context.AddFailure("TargetId", $"The BillingStatement {command.TargetId} does not exist.");
                    return;
                }

                if (target.InvoiceId.HasValue)
                {
                    context.AddFailure("TargetId", "Cannot merge: the target BillingStatement is already linked (InvoiceId).");
                }

                foreach (var id in command.SourceIds)
                {
                    var source = await _repository.GetBillingStatementByIdAsync(id);
                    if (source == null)
                    {
                        context.AddFailure("SourceIds", $"The BillingStatement {id} does not exist.");
                        continue;
                    }

                    if (source.ClientId != target.ClientId)
                    {
                        context.AddFailure("SourceIds", $"The BillingStatement {id} belongs to a different Client.");
                    }

                    if (source.InvoiceId.HasValue)
                    {
                        context.AddFailure("SourceIds", $"Cannot merge: the BillingStatement {id} is already linked (InvoiceId).");
                    }
                }
            });
        }
    }
}
