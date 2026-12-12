using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.features.Asset
{
    public class GetAssetListQueryHandler : IRequestHandler<GetAssetListQuery, List<AssetDto>>
    {
        private readonly IAssetRepository _assetRepository;

        public GetAssetListQueryHandler(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        public async Task<List<AssetDto>> Handle(GetAssetListQuery request, CancellationToken cancellationToken)
        {
            var items = await _assetRepository.GetAllAsync(cancellationToken);

            return items.Select(entity => new AssetDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Symbol = entity.Symbol,
                Currency = entity.Currency,
                AssetClassId = entity.AssetClassId,
                AssetClassName = entity.AssetClass != null ? entity.AssetClass.Name : string.Empty,
                IsActive = entity.IsActive
            }).ToList();
        }
    }
}