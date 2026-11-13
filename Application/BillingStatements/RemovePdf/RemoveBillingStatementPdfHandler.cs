using Application.IServices;
using Domain.BillingStatements;
using FluentValidation;
using MediatR;

namespace Application.BillingStatements.RemovePdf
{
    public class RemoveBillingStatementPdfHandler : IRequestHandler<RemoveBillingStatementPdfCommand, bool>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly IPdfStorage _pdfStorage;
        private readonly IValidator<RemoveBillingStatementPdfCommand> _validator;

        public RemoveBillingStatementPdfHandler(IBillingStatementRepository repository, IPdfStorage pdfStorage, IValidator<RemoveBillingStatementPdfCommand> validator)
        {
            _repository = repository;
            _pdfStorage = pdfStorage;
            _validator = validator;
        }

        public async Task<bool> Handle(RemoveBillingStatementPdfCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetBillingStatementByIdAsync(request.Id);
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
            await _repository.UpdateBillingStatementAsync(entity);

            _pdfStorage.Delete(path);
            return true;
        }
    }
}
