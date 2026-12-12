using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.features.AssetClass
{
    public class GetAssetClassListQueryHandler : IRequestHandler<GetAssetClassListQuery, List<AssetClassDto>>
    {
        private readonly IAssetClassRepository _assetClassRepository;

        public GetAssetClassListQueryHandler(IAssetClassRepository assetClassRepository)
        {
            _assetClassRepository = assetClassRepository;
        }

        public async Task<List<AssetClassDto>> Handle(GetAssetClassListQuery request, CancellationToken cancellationToken)
        {
            var items = await _assetClassRepository.GetAllAsync(cancellationToken);

            return items.Select(entity => new AssetClassDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description
            }).ToList();
        }
    }
}