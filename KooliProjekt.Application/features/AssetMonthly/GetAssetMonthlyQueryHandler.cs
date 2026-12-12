using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using MediatR;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class GetAssetMonthlyQueryHandler : IRequestHandler<GetAssetMonthlyQuery, AssetMonthlyDto>
    {
        private readonly IAssetMonthlyRepository _assetMonthlyRepository;

        public GetAssetMonthlyQueryHandler(IAssetMonthlyRepository assetMonthlyRepository)
        {
            _assetMonthlyRepository = assetMonthlyRepository;
        }

        public async Task<AssetMonthlyDto> Handle(GetAssetMonthlyQuery request, CancellationToken cancellationToken)
        {
            var entity = await _assetMonthlyRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                return null;
            }

            return new AssetMonthlyDto
            {
                Id = entity.Id,
                PortfolioId = entity.PortfolioId,
                AssetId = entity.AssetId,
                Year = entity.Year,
                Month = entity.Month,
                Quantity = entity.Quantity,
                Value = entity.Value,
                UnitValue = entity.UnitValue
            };
        }
    }
}