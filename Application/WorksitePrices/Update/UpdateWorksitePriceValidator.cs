using Domain.Worksites;
using FluentValidation;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.Update
{
    public class UpdateWorksitePriceValidator : AbstractValidator<UpdateWorksitePriceCommand>
    {
        private readonly IWorksitePriceRepository _repository;
        private readonly IWorksiteRepository _worksiteRepository;

        public UpdateWorksitePriceValidator(IWorksitePriceRepository repository, IWorksiteRepository worksiteRepository)
        {
            _repository = repository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("WorksitePrice ID must be greater than 0.");

            RuleFor(x => x.WorksiteId)
                .GreaterThan(0)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id) != null)
                .WithMessage(x => $"The Worksite record {x.WorksiteId} does not exist.");

            RuleFor(x => x.Material)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.PricePerM3)
                .GreaterThan(0);

            RuleFor(x => x.Material)
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByWorksiteIdAndMaterialAsync(cmd.WorksiteId, cmd.Material, cmd.Id))
                .WithMessage("A WorksitePrice with the same WorksiteId + Material already exists.");
        }
    }
}
