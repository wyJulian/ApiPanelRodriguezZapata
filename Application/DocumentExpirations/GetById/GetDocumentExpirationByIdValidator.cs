using FluentValidation;

namespace Application.DocumentExpirations.GetById
{
    public class GetDocumentExpirationByIdValidator : AbstractValidator<GetDocumentExpirationByIdQuery>
    {
        public GetDocumentExpirationByIdValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0).WithMessage("DocumentExpiration ID must be greater than 0.");
        }
    }
}
