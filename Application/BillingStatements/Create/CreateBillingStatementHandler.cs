using Domain.BillingStatements;
using FluentValidation;
using MediatR;

namespace Application.BillingStatements.Create
{
    public class CreateBillingStatementHandler : IRequestHandler<CreateBillingStatementCommand, BillingStatementDTO>
    {
        private readonly IBillingStatementRepository _repository;
        private readonly IValidator<CreateBillingStatementCommand> _validator;

        public CreateBillingStatementHandler(IBillingStatementRepository repository, IValidator<CreateBillingStatementCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<BillingStatementDTO> Handle(CreateBillingStatementCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new BillingStatement
            {
                Number = request.Number,
                ClientId = request.ClientId,
                Date = request.Date,
                InvoiceId = request.InvoiceId,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddBillingStatementAsync(entity);
            return new BillingStatementDTO
            {
                Id = created.Id,
                Number = created.Number,
                ClientId = created.ClientId,
                Date = created.Date,
                InvoiceId = created.InvoiceId,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate,
                HasPdf = created.PdfPath != null,
                PdfName = created.PdfName
            };
        }
    }
}
