using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class SaveAssetMonthlyCommand : IRequest<int>
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }
        public int AssetId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal Quantity { get; set; }
        public decimal Value { get; set; }
        public decimal UnitValue { get; set; }
    }

    public class SaveAssetMonthlyCommandHandler : IRequestHandler<SaveAssetMonthlyCommand, int>
    {
        private readonly IAssetMonthlyRepository _assetMonthlyRepository;

        public SaveAssetMonthlyCommandHandler(IAssetMonthlyRepository assetMonthlyRepository)
        {
            _assetMonthlyRepository = assetMonthlyRepository;
        }

        public async Task<int> Handle(SaveAssetMonthlyCommand request, CancellationToken cancellationToken)
        {
            Data.AssetMonthly entity;

            if (request.Id == 0)
            {
                entity = new Data.AssetMonthly
                {
                    PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : 1,
                    AssetId = request.AssetId > 0 ? request.AssetId : 1,
                    Year = request.Year,
                    Month = request.Month,
                    Quantity = request.Quantity,
                    Value = request.Value,
                    UnitValue = request.UnitValue
                };

                await _assetMonthlyRepository.AddAsync(entity, saveChanges: true, cancellationToken);
            }
            else
            {
                entity = await _assetMonthlyRepository.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    return 0;
                }

                entity.PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : entity.PortfolioId;
                entity.AssetId = request.AssetId > 0 ? request.AssetId : entity.AssetId;
                entity.Year = request.Year;
                entity.Month = request.Month;
                entity.Quantity = request.Quantity;
                entity.Value = request.Value;
                entity.UnitValue = request.UnitValue;

                await _assetMonthlyRepository.UpdateAsync(entity, saveChanges: true, cancellationToken);
            }

            return entity.Id;
        }
    }
}