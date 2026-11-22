using Domain.Materials;
using Domain.Worksites;
using FluentValidation;

namespace Application.Materials.Create
{
    public class CreateMaterialValidator : AbstractValidator<CreateMaterialCommand>
    {
        private readonly IMaterialRepository _repository;
        private readonly IWorksiteRepository _worksiteRepository;

        public CreateMaterialValidator(IMaterialRepository repository, IWorksiteRepository worksiteRepository)
        {
            _repository = repository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.WorksiteId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id) != null)
                .WithMessage(x => $"No se encontró la obra (código {x.WorksiteId}).");

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.DensityTonsPerM3)
                .NotNull()
                .GreaterThan(0)
                .LessThan(100);

            RuleFor(x => x.PricePerM3)
                .GreaterThan(0)
                .When(x => x.PricePerM3.HasValue);

            RuleFor(x => x).CustomAsync(async (command, context, ct) =>
            {
                var worksite = await _worksiteRepository.GetWorksiteByIdAsync(command.WorksiteId);
                if (worksite != null && worksite.ChargeType == "material" && !(command.PricePerM3 > 0))
                {
                    context.AddFailure("PricePerM3", "El valor por m³ es obligatorio cuando la obra se cobra por material.");
                }
            });

            RuleFor(x => x.Name)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByWorksiteIdAndNameAsync(cmd.WorksiteId, cmd.Name.Trim(), null))
                .WithMessage("Ya existe un material con ese nombre en esta obra.");
        }
    }
}
