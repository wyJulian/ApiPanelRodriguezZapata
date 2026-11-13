using Domain.Invoices;
using FluentValidation;
using MediatR;

namespace Application.Invoices.Update
{
    public class UpdateInvoiceHandler : IRequestHandler<UpdateInvoiceCommand, InvoiceDTO?>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IValidator<UpdateInvoiceCommand> _validator;

        public UpdateInvoiceHandler(IInvoiceRepository repository, IValidator<UpdateInvoiceCommand> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<InvoiceDTO?> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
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

            entity.Number = request.Number;
            entity.ClientId = request.ClientId;
            entity.IssueDate = request.IssueDate;
            entity.Amount = request.Amount;
            entity.Status = request.Status;
            entity.PaidDate = request.PaidDate;
            entity.ModifiedDate = DateTime.UtcNow;

            var updated = await _repository.UpdateInvoiceAsync(entity);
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
