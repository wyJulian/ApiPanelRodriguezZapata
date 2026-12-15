using Application.Clients.Delete;
using Application.Materials.Delete;
using Application.Pages.Delete;
using Application.Roles.Delete;
using Application.Trucks.Delete;
using Application.Worksites.Delete;
using Domain.Clients;
using Domain.Materials;
using Domain.Pages;
using Domain.Reports;
using Domain.Roles;
using Domain.Trucks;
using Domain.Worksites;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System.Text.RegularExpressions;

namespace Application.DeleteBlocks.Get
{
    public class GetDeleteBlocksHandler : IRequestHandler<GetDeleteBlocksQuery, List<DeleteBlockDTO>>
    {
        private readonly IClientRepository _clientRepository;
        private readonly IWorksiteRepository _worksiteRepository;
        private readonly ITruckRepository _truckRepository;
        private readonly IMaterialRepository _materialRepository;
        private readonly IPageRepository _pageRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IValidator<DeleteClientCommand> _clientValidator;
        private readonly IValidator<DeleteWorksiteCommand> _worksiteValidator;
        private readonly IValidator<DeleteTruckCommand> _truckValidator;
        private readonly IValidator<DeleteMaterialCommand> _materialValidator;
        private readonly IValidator<DeletePageCommand> _pageValidator;
        private readonly IValidator<DeleteRoleCommand> _roleValidator;

        public GetDeleteBlocksHandler(IClientRepository clientRepository, IWorksiteRepository worksiteRepository, ITruckRepository truckRepository, IMaterialRepository materialRepository, IPageRepository pageRepository, IRoleRepository roleRepository, IValidator<DeleteClientCommand> clientValidator, IValidator<DeleteWorksiteCommand> worksiteValidator, IValidator<DeleteTruckCommand> truckValidator, IValidator<DeleteMaterialCommand> materialValidator, IValidator<DeletePageCommand> pageValidator, IValidator<DeleteRoleCommand> roleValidator)
        {
            _clientRepository = clientRepository;
            _worksiteRepository = worksiteRepository;
            _truckRepository = truckRepository;
            _materialRepository = materialRepository;
            _pageRepository = pageRepository;
            _roleRepository = roleRepository;
            _clientValidator = clientValidator;
            _worksiteValidator = worksiteValidator;
            _truckValidator = truckValidator;
            _materialValidator = materialValidator;
            _pageValidator = pageValidator;
            _roleValidator = roleValidator;
        }

        public async Task<List<DeleteBlockDTO>> Handle(GetDeleteBlocksQuery request, CancellationToken cancellationToken)
        {
            return request.Entity switch
            {
                "client" => await Check((await _clientRepository.GetAllClientsAsync()).Select(x => x.Id), id => new DeleteClientCommand { Id = id }, _clientValidator, cancellationToken),
                "worksite" => await Check((await _worksiteRepository.GetAllWorksitesAsync()).Select(x => x.Id), id => new DeleteWorksiteCommand { Id = id }, _worksiteValidator, cancellationToken),
                "truck" => await Check((await _truckRepository.GetAllTrucksAsync()).Select(x => x.Id), id => new DeleteTruckCommand { Id = id }, _truckValidator, cancellationToken),
                "material" => await Check((await _materialRepository.GetAllMaterialsAsync()).Select(x => x.Id), id => new DeleteMaterialCommand { Id = id }, _materialValidator, cancellationToken),
                "page" => await Check((await _pageRepository.GetAllPagesAsync()).Select(x => x.Id), id => new DeletePageCommand { Id = id }, _pageValidator, cancellationToken),
                "role" => await Check((await _roleRepository.GetAllRolesAsync()).Select(x => x.Id), id => new DeleteRoleCommand { Id = id }, _roleValidator, cancellationToken),
                _ => new List<DeleteBlockDTO>()
            };
        }

        private static async Task<List<DeleteBlockDTO>> Check<T>(IEnumerable<int> ids, Func<int, T> create, IValidator<T> validator, CancellationToken cancellationToken)
        {
            var blocks = new List<DeleteBlockDTO>();
            foreach (var id in ids)
            {
                var result = await validator.ValidateAsync(create(id), cancellationToken);
                if (!result.IsValid)
                {
                    blocks.Add(new DeleteBlockDTO { Id = id, Reason = Reason(result.Errors) });
                }
            }

            return blocks;
        }

        private static string Reason(IEnumerable<ValidationFailure> errors)
        {
            var related = errors.Where(e => e.ErrorCode == "RELATED_RECORDS").ToList();
            if (related.Count == 0)
            {
                return errors.First().ErrorMessage;
            }

            var parts = related.Select(e => Regex.Match(e.ErrorMessage, @"^Tiene (.+?)\. ")).Where(m => m.Success).Select(m => m.Groups[1].Value).ToList();
            return parts.Count == 0
                ? related[0].ErrorMessage
                : $"Tiene {string.Join(", ", parts)}. Elimínalos o desvincúlalos primero.";
        }
    }
}
