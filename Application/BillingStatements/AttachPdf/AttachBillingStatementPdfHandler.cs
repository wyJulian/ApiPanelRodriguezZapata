using Application.IServices;
using Domain.BillingStatements;
using FluentValidation;
using MediatR;

namespace Application.BillingStatements.AttachPdf
{
    public class AttachBillingStatementPdfHandler : IRequestHandler<AttachBillingStatementPdfCommand, BillingStatementDTO?>
    {
        private const string Folder = "PdfsRelaciones";

        private readonly IBillingStatementRepository _repository;
        private readonly IPdfStorage _pdfStorage;
        private readonly IValidator<AttachBillingStatementPdfCommand> _validator;

        public AttachBillingStatementPdfHandler(IBillingStatementRepository repository, IPdfStorage pdfStorage, IValidator<AttachBillingStatementPdfCommand> validator)
        {
            _repository = repository;
            _pdfStorage = pdfStorage;
            _validator = validator;
        }

        public async Task<BillingStatementDTO?> Handle(AttachBillingStatementPdfCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetBillingStatementByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            var previousPath = entity.PdfPath;
            var newPath = await _pdfStorage.SaveAsync(Folder, request.Content);

            BillingStatement updated;
            try
            {
                entity.PdfPath = newPath;
                entity.PdfName = Path.GetFileName(request.FileName);
                entity.ModifiedDate = DateTime.UtcNow;
                updated = await _repository.UpdateBillingStatementAsync(entity);
            }
            catch
            {
                _pdfStorage.Delete(newPath);
                throw;
            }

            if (previousPath != null)
            {
                _pdfStorage.Delete(previousPath);
            }

            return new BillingStatementDTO
            {
                Id = updated.Id,
                Number = updated.Number,
                ClientId = updated.ClientId,
                Date = updated.Date,
                FromDate = updated.FromDate,
                ToDate = updated.ToDate,
                InvoiceId = updated.InvoiceId,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate,
                HasPdf = updated.PdfPath != null,
                PdfName = updated.PdfName
            };
        }
    }
}
