using Domain.DocumentExpirations;
using Domain.Trucks;
using FluentValidation;

namespace Application.DocumentExpirations.Create
{
    public class CreateDocumentExpirationValidator : AbstractValidator<CreateDocumentExpirationCommand>
    {
        private readonly ITruckRepository _truckRepository;

        public CreateDocumentExpirationValidator(ITruckRepository truckRepository)
        {
            _truckRepository = truckRepository;

            RuleFor(x => x.TruckId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró la volqueta (código {x.TruckId}).");

            RuleFor(x => x.Document)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}
