using Domain.BillingStatements;
using FluentValidation;
using MediatR;

namespace Application.BillingStatements.GetById
{
    public class GetBillingStatementByIdHandler : IRequestHandler<GetBillingStatementByIdQuery, BillingStatementDTO?>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly IValidator<GetBillingStatementByIdQuery> _validator;

        public GetBillingStatementByIdHandler(IBillingStatementRepository repository, IValidator<GetBillingStatementByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<BillingStatementDTO?> Handle(GetBillingStatementByIdQuery request, CancellationToken cancellationToken)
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

            return new BillingStatementDTO
            {
                Id = entity.Id,
                Number = entity.Number,
                ClientId = entity.ClientId,
                Date = entity.Date,
                FromDate = entity.FromDate,
                ToDate = entity.ToDate,
                InvoiceId = entity.InvoiceId,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate,
                HasPdf = entity.PdfPath != null,
                PdfName = entity.PdfName
            };
        }
    }
}
