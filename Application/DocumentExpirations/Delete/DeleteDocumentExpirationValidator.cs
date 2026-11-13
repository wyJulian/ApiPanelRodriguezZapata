using FluentValidation;

namespace Application.DocumentExpirations.Delete
{
    public class DeleteDocumentExpirationValidator : AbstractValidator<DeleteDocumentExpirationCommand>
    {


        public DeleteDocumentExpirationValidator()
        {


            RuleFor(x => x.Id).GreaterThan(0).WithMessage("DocumentExpiration ID must be greater than 0.");

        }
    }
}
