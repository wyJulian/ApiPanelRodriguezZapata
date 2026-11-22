using Domain.Materials;
using Domain.Trips;
using FluentValidation;
using FluentValidation.Results;

namespace Application.Materials.Delete
{
    public class DeleteMaterialValidator : AbstractValidator<DeleteMaterialCommand>
    {
        private readonly IMaterialRepository _repository;
        private readonly ITripRepository _tripRepository;

        public DeleteMaterialValidator(IMaterialRepository repository, ITripRepository tripRepository)
        {
            _repository = repository;
            _tripRepository = tripRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("El código no es válido.");

            RuleFor(x => x.Id).CustomAsync(async (id, context, ct) =>
            {
                var material = await _repository.GetMaterialByIdAsync(id);
                if (material == null)
                {
                    return;
                }

                var total = await _tripRepository.CountByWorksiteIdAndMaterialAsync(material.WorksiteId, material.Name);
                if (total > 0)
                {
                    context.AddFailure(new ValidationFailure("Id", $"Tiene registros relacionados (viajes: {total}). Elimínalos o desvincúlalos primero.") { ErrorCode = "RELATED_RECORDS" });
                }
            });
        }
    }
}
