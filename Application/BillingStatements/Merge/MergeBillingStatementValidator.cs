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
                .WithMessage("El código de la relación de destino no es válido.");

            RuleFor(x => x.SourceIds)
                .NotEmpty()
                .WithMessage("Elige al menos una relación para unir.");

            RuleFor(x => x.SourceIds)
                .Must((command, ids) => ids.Distinct().Count() == ids.Count && !ids.Contains(command.TargetId))
                .WithMessage("Las relaciones elegidas no pueden repetirse ni incluir la de destino.");

            RuleFor(x => x).CustomAsync(async (command, context, ct) =>
            {
                var target = await _repository.GetBillingStatementByIdAsync(command.TargetId);
                if (target == null)
                {
                    context.AddFailure("TargetId", $"No se encontró la relación (código {command.TargetId}).");
                    return;
                }

                if (target.InvoiceId.HasValue)
                {
                    context.AddFailure("TargetId", "No se puede unir: la relación de destino ya tiene una factura.");
                }

                if (target.PdfPath != null)
                {
                    context.AddFailure("TargetId", PdfMessage(target.Number));
                }

                foreach (var id in command.SourceIds)
                {
                    var source = await _repository.GetBillingStatementByIdAsync(id);
                    if (source == null)
                    {
                        context.AddFailure("SourceIds", $"No se encontró la relación (código {id}).");
                        continue;
                    }

                    if (source.ClientId != target.ClientId)
                    {
                        context.AddFailure("SourceIds", $"La relación {id} es de otro cliente.");
                    }

                    if (source.InvoiceId.HasValue)
                    {
                        context.AddFailure("SourceIds", $"No se puede unir: la relación {id} ya tiene una factura.");
                    }

                    if (source.PdfPath != null)
                    {
                        context.AddFailure("SourceIds", PdfMessage(source.Number));
                    }
                }
            });
        }

        private static string PdfMessage(int number) =>
            $"No se puede unir: la relación n.º {number} tiene un PDF adjunto. Quita los PDF de las relaciones a unir y adjunta uno nuevo a la relación unida.";
    }
}
