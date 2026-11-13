using Application.IServices;
using Domain.Invoices;
using FluentValidation;
using MediatR;

namespace Application.Invoices.RemovePdf
{
    public class RemoveInvoicePdfHandler : IRequestHandler<RemoveInvoicePdfCommand, bool>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IPdfStorage _pdfStorage;
        private readonly IValidator<RemoveInvoicePdfCommand> _validator;

        public RemoveInvoicePdfHandler(IInvoiceRepository repository, IPdfStorage pdfStorage, IValidator<RemoveInvoicePdfCommand> validator)
        {
            _repository = repository;
            _pdfStorage = pdfStorage;
            _validator = validator;
        }

        public async Task<bool> Handle(RemoveInvoicePdfCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetInvoiceByIdAsync(request.Id);
            if (entity == null)
            {
                return false;
            }

            var path = entity.PdfPath;
            if (path == null)
            {
                return true;
            }

            entity.PdfPath = null;
            entity.PdfName = null;
            entity.ModifiedDate = DateTime.UtcNow;
            await _repository.UpdateInvoiceAsync(entity);

            _pdfStorage.Delete(path);
            return true;
        }
    }
}
