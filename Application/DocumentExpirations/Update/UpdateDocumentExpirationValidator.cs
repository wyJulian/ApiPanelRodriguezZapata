using Domain.DocumentExpirations;
using Domain.Trucks;
using FluentValidation;

namespace Application.DocumentExpirations.Update
{
    public class UpdateDocumentExpirationValidator : AbstractValidator<UpdateDocumentExpirationCommand>
    {
        private readonly ITruckRepository _truckRepository;

        public UpdateDocumentExpirationValidator(ITruckRepository truckRepository)
        {
            _truckRepository = truckRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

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
