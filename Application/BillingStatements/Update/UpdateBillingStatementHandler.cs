using Domain.BillingStatements;
using FluentValidation;
using MediatR;

namespace Application.BillingStatements.Update
{
    public class UpdateBillingStatementHandler : IRequestHandler<UpdateBillingStatementCommand, BillingStatementDTO?>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly IValidator<UpdateBillingStatementCommand> _validator;

        public UpdateBillingStatementHandler(IBillingStatementRepository repository, IValidator<UpdateBillingStatementCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<BillingStatementDTO?> Handle(UpdateBillingStatementCommand request, CancellationToken cancellationToken)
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

            entity.Number = request.Number;
            entity.ClientId = request.ClientId;
            entity.Date = request.Date;
            entity.FromDate = request.FromDate;
            entity.ToDate = request.ToDate;
            entity.InvoiceId = request.InvoiceId;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateBillingStatementAsync(entity);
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
