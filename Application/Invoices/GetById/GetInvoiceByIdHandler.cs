using Domain.Invoices;
using FluentValidation;
using MediatR;

namespace Application.Invoices.GetById
{
    public class GetInvoiceByIdHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDTO?>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IValidator<GetInvoiceByIdQuery> _validator;

        public GetInvoiceByIdHandler(IInvoiceRepository repository, IValidator<GetInvoiceByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<InvoiceDTO?> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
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

            return new InvoiceDTO
            {
                Id = entity.Id,
                Number = entity.Number,
                ClientId = entity.ClientId,
                IssueDate = entity.IssueDate,
                Amount = entity.Amount,
                Status = entity.Status,
                PaidDate = entity.PaidDate,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate,
                HasPdf = entity.PdfPath != null,
                PdfName = entity.PdfName
            };
        }
    }
}
