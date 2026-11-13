using Domain.Worksites;
using FluentValidation;
using Domain.WorksitePrices;

namespace Application.WorksitePrices.Create
{
    public class CreateWorksitePriceValidator : AbstractValidator<CreateWorksitePriceCommand>
    {
        private readonly IWorksitePriceRepository _repository;
        private readonly IWorksiteRepository _worksiteRepository;

        public CreateWorksitePriceValidator(IWorksitePriceRepository repository, IWorksiteRepository worksiteRepository)
        {
            _repository = repository;
            _worksiteRepository = worksiteRepository;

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
                .MustAsync(async (cmd, v, ct) => !await _repository.ExistsByWorksiteIdAndMaterialAsync(cmd.WorksiteId, cmd.Material, null))
                .WithMessage("A WorksitePrice with the same WorksiteId + Material already exists.");
        }
    }
}
