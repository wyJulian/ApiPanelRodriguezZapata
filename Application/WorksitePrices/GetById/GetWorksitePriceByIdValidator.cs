using FluentValidation;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.GetById
{
    public class GetWorksitePriceByIdValidator : AbstractValidator<GetWorksitePriceByIdQuery>
    {
        public GetWorksitePriceByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("WorksitePrice ID must be greater than 0.");
        }
    }
}
