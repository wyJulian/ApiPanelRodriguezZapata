using Domain.Invoices;
using FluentValidation;
using MediatR;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.GetById
{
    public class GetInvoicePaymentByIdHandler : IRequestHandler<GetInvoicePaymentByIdQuery, InvoicePaymentDTO?>
    {
        private readonly IInvoicePaymentRepository _repository;
        private readonly IValidator<GetInvoicePaymentByIdQuery> _validator;

        public GetInvoicePaymentByIdHandler(IInvoicePaymentRepository repository, IValidator<GetInvoicePaymentByIdQuery> validator)
        {
            _repository = repository;
            _validator = validator;
        }

        public async Task<InvoicePaymentDTO?> Handle(GetInvoicePaymentByIdQuery request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            var entity = await _repository.GetInvoicePaymentByIdAsync(request.Id);
            if (entity == null)
            {
                return null;
            }

            return new InvoicePaymentDTO
            {
                Id = entity.Id,
                InvoiceId = entity.InvoiceId,
                Date = entity.Date,
                Amount = entity.Amount,
                Note = entity.Note,
                RecordedBy = entity.RecordedBy,
                CreatedDate = entity.CreatedDate,
                ModifiedDate = entity.ModifiedDate
            };
        }
    }
}
