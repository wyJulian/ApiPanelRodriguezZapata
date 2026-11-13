using Domain.Invoices;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.InvoicePayments;

namespace Application.InvoicePayments.Create
{
    public class CreateInvoicePaymentHandler : IRequestHandler<CreateInvoicePaymentCommand, InvoicePaymentDTO>
    {
        private readonly IInvoicePaymentRepository _repository;
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IValidator<CreateInvoicePaymentCommand> _validator;

        public CreateInvoicePaymentHandler(IInvoicePaymentRepository repository, IInvoiceRepository invoiceRepository, IValidator<CreateInvoicePaymentCommand> validator)
        {
            _repository = repository;
            _invoiceRepository = invoiceRepository;
            _validator = validator;
        }

        public async Task<InvoicePaymentDTO> Handle(CreateInvoicePaymentCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var entity = new InvoicePayment
            {
                InvoiceId = request.InvoiceId,
                Date = request.Date,
                Amount = request.Amount,
                Note = request.Note,
                RecordedBy = request.RecordedBy,
                CreatedDate = DateTime.UtcNow
            };

            var created = await _repository.AddInvoicePaymentAsync(entity);

            var invoice = (await _invoiceRepository.GetInvoiceByIdAsync(request.InvoiceId))!;
            var payments = await _repository.GetAllInvoicePaymentsAsync(request.InvoiceId);
            var isPaid = payments.Count > 0 && payments.Sum(x => x.Amount) >= invoice.Amount;
            invoice.Status = isPaid ? "paid" : "pending";
            invoice.PaidDate = isPaid ? payments.Max(x => x.Date) : null;
            invoice.ModifiedDate = DateTime.UtcNow;
            await _invoiceRepository.UpdateInvoiceAsync(invoice);

            scope.Complete();
            return new InvoicePaymentDTO
            {
                Id = created.Id,
                InvoiceId = created.InvoiceId,
                Date = created.Date,
                Amount = created.Amount,
                Note = created.Note,
                RecordedBy = created.RecordedBy,
                CreatedDate = created.CreatedDate,
                ModifiedDate = created.ModifiedDate
            };
        }
    }
}
