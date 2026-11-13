using Domain.Expenses;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;

namespace Application.Expenses.Update
{
    public class UpdateExpenseValidator : AbstractValidator<UpdateExpenseCommand>
    {
        private readonly ITruckRepository _truckRepository;
        private readonly IWorksiteRepository _worksiteRepository;

        public UpdateExpenseValidator(ITruckRepository truckRepository, IWorksiteRepository worksiteRepository)
        {
            _truckRepository = truckRepository;
            _worksiteRepository = worksiteRepository;

            RuleFor(x => x.Id).GreaterThan(0).WithMessage("Expense ID must be greater than 0.");

            RuleFor(x => x.TruckId)
                .MustAsync(async (id, ct) => await _truckRepository.GetTruckByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Truck record {x.TruckId} does not exist.")
                .When(x => x.TruckId.HasValue);

            RuleFor(x => x.Category)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .MaximumLength(500);

            RuleFor(x => x.Supplier)
                .MaximumLength(150);

            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.WorksiteId)
                .MustAsync(async (id, ct) => await _worksiteRepository.GetWorksiteByIdAsync(id!.Value) != null)
                .WithMessage(x => $"The Worksite record {x.WorksiteId} does not exist.")
                .When(x => x.WorksiteId.HasValue);
        }
    }
}
