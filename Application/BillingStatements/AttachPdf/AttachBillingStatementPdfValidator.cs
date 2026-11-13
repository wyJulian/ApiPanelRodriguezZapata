using FluentValidation;

namespace Application.BillingStatements.AttachPdf
{
    public class AttachBillingStatementPdfValidator : AbstractValidator<AttachBillingStatementPdfCommand>
    {
        private const long MaxBytes = 10 * 1024 * 1024;

        public AttachBillingStatementPdfValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("BillingStatement ID must be greater than 0.");

            RuleFor(x => x.FileName)
                .NotEmpty()
                .MaximumLength(255)
                .Must(name => Path.GetExtension(name).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
                .WithMessage("The file must be a PDF.");

            RuleFor(x => x.Length)
                .GreaterThan(0)
                .LessThanOrEqualTo(MaxBytes)
                .WithMessage("The PDF must be between 1 byte and 10 MB.");

            RuleFor(x => x.Content).MustAsync(async (content, ct) =>
            {
                var header = new byte[5];
                var read = await content.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false, ct);
                content.Seek(0, SeekOrigin.Begin);
                return read == header.Length && header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46 && header[4] == 0x2D;
            })
            .WithMessage("The file is not a valid PDF.");
        }
    }
}
