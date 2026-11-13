using Application.IServices;
using Domain.BillingStatements;
using FluentValidation;
using MediatR;

namespace Application.BillingStatements.GetPdf
{
    public class GetBillingStatementPdfHandler : IRequestHandler<GetBillingStatementPdfQuery, BillingStatementPdfDTO?>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly IPdfStorage _pdfStorage;
        private readonly IValidator<GetBillingStatementPdfQuery> _validator;

        public GetBillingStatementPdfHandler(IBillingStatementRepository repository, IPdfStorage pdfStorage, IValidator<GetBillingStatementPdfQuery> validator)
        {
            _repository = repository;
            _pdfStorage = pdfStorage;
            _validator = validator;
        }

        public async Task<BillingStatementPdfDTO?> Handle(GetBillingStatementPdfQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetBillingStatementByIdAsync(request.Id);
            if (entity?.PdfPath == null)
            {
                return null;
            }

            var content = _pdfStorage.Open(entity.PdfPath);
            if (content == null)
            {
                return null;
            }

            return new BillingStatementPdfDTO
            {
                FileName = entity.PdfName ?? "document.pdf",
                Content = content
            };
        }
    }
}
