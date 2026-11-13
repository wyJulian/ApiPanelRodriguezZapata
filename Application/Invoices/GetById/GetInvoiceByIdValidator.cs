using FluentValidation;
using Domain.Invoices;

namespace Application.Invoices.GetById
{
    public class GetInvoiceByIdValidator : AbstractValidator<GetInvoiceByIdQuery>
    {
        public GetInvoiceByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Invoice ID must be greater than 0.");
        }
    }
}
