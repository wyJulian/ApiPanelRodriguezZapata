using Application.IServices;
using Domain.Invoices;
using FluentValidation;
using MediatR;

namespace Application.Invoices.AttachPdf
{
    public class AttachInvoicePdfHandler : IRequestHandler<AttachInvoicePdfCommand, InvoiceDTO?>
    {
        private const string Folder = "PdfsFacturas";

        private readonly IInvoiceRepository _repository;
        private readonly IPdfStorage _pdfStorage;
        private readonly IValidator<AttachInvoicePdfCommand> _validator;

        public AttachInvoicePdfHandler(IInvoiceRepository repository, IPdfStorage pdfStorage, IValidator<AttachInvoicePdfCommand> validator)
        {
            _repository = repository;
            _pdfStorage = pdfStorage;
            _validator = validator;
        }

        public async Task<InvoiceDTO?> Handle(AttachInvoicePdfCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetInvoiceByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            var previousPath = entity.PdfPath;
            var newPath = await _pdfStorage.SaveAsync(Folder, request.Content);

            Invoice updated;
            try
            {
                entity.PdfPath = newPath;
                entity.PdfName = Path.GetFileName(request.FileName);
                entity.ModifiedDate = DateTime.UtcNow;
                updated = await _repository.UpdateInvoiceAsync(entity);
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

            return new InvoiceDTO
            {
                Id = updated.Id,
                Number = updated.Number,
                ClientId = updated.ClientId,
                IssueDate = updated.IssueDate,
                Amount = updated.Amount,
                Status = updated.Status,
                PaidDate = updated.PaidDate,
                CreatedDate = updated.CreatedDate,
                ModifiedDate = updated.ModifiedDate,
                HasPdf = updated.PdfPath != null,
                PdfName = updated.PdfName
            };
        }
    }
}
