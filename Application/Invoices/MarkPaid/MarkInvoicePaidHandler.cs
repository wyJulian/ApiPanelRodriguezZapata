using Domain.Invoices;
using FluentValidation;
using MediatR;
using System.Transactions;
using Domain.InvoicePayments;

namespace Application.Invoices.MarkPaid
{
    public class MarkInvoicePaidHandler : IRequestHandler<MarkInvoicePaidCommand, InvoiceDTO>
    {
        private readonly IInvoiceRepository _repository;
        private readonly IInvoicePaymentRepository _paymentRepository;
        private readonly IValidator<MarkInvoicePaidCommand> _validator;

        public MarkInvoicePaidHandler(IInvoiceRepository repository, IInvoicePaymentRepository paymentRepository, IValidator<MarkInvoicePaidCommand> validator)
        {
            _repository = repository;
            _paymentRepository = paymentRepository;
            _validator = validator;
        }

        public async Task<InvoiceDTO> Handle(MarkInvoicePaidCommand request, CancellationToken cancellationToken)
        {
            var validationResult = await _validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                throw new ValidationException(validationResult.Errors);
            }

            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);

            var invoice = (await _repository.GetInvoiceByIdAsync(request.Id))!;
            var balance = invoice.Amount - (await _paymentRepository.GetAllInvoicePaymentsAsync(request.Id)).Sum(x => x.Amount);
            if (balance > 0)
            {
                await _paymentRepository.AddInvoicePaymentAsync(new InvoicePayment
                {
                    InvoiceId = request.Id,
                    Date = request.Date,
                    Amount = balance,
                    Note = "Marcada como pagada",
                    RecordedBy = request.RecordedBy,
                    CreatedDate = DateTime.UtcNow
                });
            }

            invoice.Status = "paid";
            invoice.PaidDate = request.Date;
            invoice.ModifiedDate = DateTime.UtcNow;
            var updated = await _repository.UpdateInvoiceAsync(invoice);

            scope.Complete();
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
