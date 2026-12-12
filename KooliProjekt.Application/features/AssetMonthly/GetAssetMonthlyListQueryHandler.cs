using MediatR;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class GetAssetMonthlyListQueryHandler : IRequestHandler<GetAssetMonthlyListQuery, List<AssetMonthlyDto>>
    {
        private readonly IAssetMonthlyRepository _assetMonthlyRepository;

        public GetAssetMonthlyListQueryHandler(IAssetMonthlyRepository assetMonthlyRepository)
        {
            _assetMonthlyRepository = assetMonthlyRepository;
        }

        public async Task<List<AssetMonthlyDto>> Handle(GetAssetMonthlyListQuery request, CancellationToken cancellationToken)
        {
            var items = await _assetMonthlyRepository.GetAllAsync(cancellationToken);

            return items.Select(entity => new AssetMonthlyDto
            {
                Id = entity.Id,
                PortfolioId = entity.PortfolioId,
                AssetId = entity.AssetId,
                Year = entity.Year,
                Month = entity.Month,
                Quantity = entity.Quantity,
                Value = entity.Value,
                UnitValue = entity.UnitValue
            }).ToList();
        }
    }
}