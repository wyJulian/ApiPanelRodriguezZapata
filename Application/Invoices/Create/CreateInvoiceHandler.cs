using Domain.Invoices;
using FluentValidation;
using MediatR;

namespace Application.Invoices.Create
{
    public class CreateInvoiceHandler : IRequestHandler<CreateInvoiceCommand, InvoiceDTO>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IValidator<CreateInvoiceCommand> _validator;

        public CreateInvoiceHandler(IInvoiceRepository repository, IValidator<CreateInvoiceCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<InvoiceDTO> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = new Invoice
            {
                Number = request.Number,
                ClientId = request.ClientId,
                IssueDate = request.IssueDate,
                Amount = request.Amount,
                Status = request.Status,
                PaidDate = request.PaidDate,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddInvoiceAsync(entity);
            return new InvoiceDTO
            {
                Id = created.Id,
                Number = created.Number,
                ClientId = created.ClientId,
                IssueDate = created.IssueDate,
                Amount = created.Amount,
                Status = created.Status,
                PaidDate = created.PaidDate,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate,
                HasPdf = created.PdfPath != null,
                PdfName = created.PdfName
            };
        }
    }
}
