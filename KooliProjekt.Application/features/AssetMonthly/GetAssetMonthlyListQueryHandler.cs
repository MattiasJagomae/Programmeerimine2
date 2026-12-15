using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class GetAssetMonthlyListQueryHandler : IRequestHandler<GetAssetMonthlyListQuery, OperationResult<PagedResult<AssetMonthlyDto>>>
    {
        private readonly IAssetMonthlyRepository _assetMonthlyRepository;

        public GetAssetMonthlyListQueryHandler(IAssetMonthlyRepository assetMonthlyRepository)
        {
            _assetMonthlyRepository = assetMonthlyRepository;
        }

        public async Task<OperationResult<PagedResult<AssetMonthlyDto>>> Handle(GetAssetMonthlyListQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AssetMonthlyDto>>();
            result.Value = PagedResult<AssetMonthlyDto>.Empty(request.PageSize);

            if (request.PortfolioId.HasValue && request.PortfolioId.Value <= 0)
            {
                return result;
            }

            if (request.AssetId.HasValue && request.AssetId.Value <= 0)
            {
                return result;
            }

            if (request.Month.HasValue && (request.Month.Value < 1 || request.Month.Value > 12))
            {
                return result;
            }

            if (request.YearFrom.HasValue && request.YearTo.HasValue && request.YearFrom.Value > request.YearTo.Value)
            {
                return result;
            }

            if (request.MinValue.HasValue && request.MaxValue.HasValue && request.MinValue.Value > request.MaxValue.Value)
            {
                return result;
            }

            var items = await _assetMonthlyRepository.GetAllAsync(cancellationToken);
            var query = items.AsQueryable();

            if (request.PortfolioId.HasValue)
            {
                query = query.Where(x => x.PortfolioId == request.PortfolioId.Value);
            }

            if (request.AssetId.HasValue)
            {
                query = query.Where(x => x.AssetId == request.AssetId.Value);
            }

            if (request.Year.HasValue)
            {
                query = query.Where(x => x.Year == request.Year.Value);
            }

            if (request.Month.HasValue)
            {
                query = query.Where(x => x.Month == request.Month.Value);
            }

            if (request.YearFrom.HasValue)
            {
                query = query.Where(x => x.Year >= request.YearFrom.Value);
            }

            if (request.YearTo.HasValue)
            {
                query = query.Where(x => x.Year <= request.YearTo.Value);
            }

            if (request.MinValue.HasValue)
            {
                query = query.Where(x => x.Value >= request.MinValue.Value);
            }

            if (request.MaxValue.HasValue)
            {
                query = query.Where(x => x.Value <= request.MaxValue.Value);
            }

            var orderedDtos = query
                .OrderByDescending(x => x.Year)
                .ThenByDescending(x => x.Month)
                .ThenByDescending(x => x.Id)
                .Select(entity => new AssetMonthlyDto
                {
                    Id = entity.Id,
                    PortfolioId = entity.PortfolioId,
                    AssetId = entity.AssetId,
                    Year = entity.Year,
                    Month = entity.Month,
                    Quantity = entity.Quantity,
                    Value = entity.Value,
                    UnitValue = entity.UnitValue
                })
                .ToList();

            var totalCount = orderedDtos.Count;
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            result.Value = new PagedResult<AssetMonthlyDto>
            {
                Results = orderedDtos.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return result;
        }
    }
}