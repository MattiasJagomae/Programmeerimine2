using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicAssetsQueryHandler : IRequestHandler<GetPublicAssetsQuery, OperationResult<List<AssetDto>>>
    {
        private readonly IAssetRepository _assetRepository;

        public GetPublicAssetsQueryHandler(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        public async Task<OperationResult<List<AssetDto>>> Handle(GetPublicAssetsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<List<AssetDto>>();

            var assets = await _assetRepository.GetAllAsync(cancellationToken);

            result.Value = assets
                .OrderBy(a => a.Id)
                .Select(a => new AssetDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    Symbol = a.Symbol,
                    Currency = a.Currency,
                    AssetClassId = a.AssetClassId,
                    AssetClassName = a.AssetClass != null ? a.AssetClass.Name : string.Empty,
                    IsActive = a.IsActive
                })
                .ToList();

            return result;
        }
    }
}