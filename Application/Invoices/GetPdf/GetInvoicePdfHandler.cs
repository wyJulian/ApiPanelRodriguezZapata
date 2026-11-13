using Application.IServices;
using Domain.Invoices;
using FluentValidation;
using MediatR;

namespace Application.Invoices.GetPdf
{
    public class GetInvoicePdfHandler : IRequestHandler<GetInvoicePdfQuery, InvoicePdfDTO?>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IPdfStorage _pdfStorage;
        private readonly IValidator<GetInvoicePdfQuery> _validator;

        public GetInvoicePdfHandler(IInvoiceRepository repository, IPdfStorage pdfStorage, IValidator<GetInvoicePdfQuery> validator)
        {
            _repository = repository;
            _pdfStorage = pdfStorage;
            _validator = validator;
        }

        public async Task<InvoicePdfDTO?> Handle(GetInvoicePdfQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetInvoiceByIdAsync(request.Id);
            if (entity?.PdfPath == null)
            {
                return null;
            }

            var content = _pdfStorage.Open(entity.PdfPath);
            if (content == null)
            {
                return null;
            }

            return new InvoicePdfDTO
            {
                FileName = entity.PdfName ?? "document.pdf",
                Content = content
            };
        }
    }
}
