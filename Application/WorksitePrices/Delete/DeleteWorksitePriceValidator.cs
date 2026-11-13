using FluentValidation;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.Delete
{
    public class DeleteWorksitePriceValidator : AbstractValidator<DeleteWorksitePriceCommand>
    {


        public DeleteWorksitePriceValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("WorksitePrice ID must be greater than 0.");

        }
    }
}
