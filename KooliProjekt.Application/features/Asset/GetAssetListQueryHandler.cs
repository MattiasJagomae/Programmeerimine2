using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.Asset
{
    public class GetAssetListQueryHandler : IRequestHandler<GetAssetListQuery, OperationResult<PagedResult<AssetDto>>>
    {
        private readonly IAssetRepository _assetRepository;

        public GetAssetListQueryHandler(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        public async Task<OperationResult<PagedResult<AssetDto>>> Handle(GetAssetListQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AssetDto>>();
            result.Value = PagedResult<AssetDto>.Empty(request.PageSize);

            if (request.AssetClassId <= 0)
            {
                return result;
            }

            if (request.IdFrom.HasValue && request.IdFrom.Value <= 0)
            {
                return result;
            }

            if (request.IdFrom.HasValue && request.IdTo.HasValue && request.IdFrom.Value > request.IdTo.Value)
            {
                return result;
            }

            var items = await _assetRepository.GetAllAsync(cancellationToken);
            var query = items.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var cleaned = request.Search.Trim();
                query = query.Where(a =>
                    (!string.IsNullOrEmpty(a.Name) && a.Name.Contains(cleaned)) ||
                    (!string.IsNullOrEmpty(a.Symbol) && a.Symbol.Contains(cleaned)) ||
                    (!string.IsNullOrEmpty(a.Description) && a.Description.Contains(cleaned)));
            }

            if (!string.IsNullOrWhiteSpace(request.Currency))
            {
                var cleanedCurrency = request.Currency.Trim();
                query = query.Where(a => a.Currency == cleanedCurrency);
            }

            if (request.AssetClassId.HasValue)
            {
                query = query.Where(a => a.AssetClassId == request.AssetClassId.Value);
            }

            if (request.IdFrom.HasValue)
            {
                query = query.Where(a => a.Id >= request.IdFrom.Value);
            }

            if (request.IdTo.HasValue)
            {
                query = query.Where(a => a.Id <= request.IdTo.Value);
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(a => a.IsActive == request.IsActive.Value);
            }

            if (request.HasTransactions.HasValue)
            {
                if (request.HasTransactions.Value)
                {
                    query = query.Where(a => a.Transactions != null && a.Transactions.Any());
                }
                else
                {
                    query = query.Where(a => a.Transactions == null || !a.Transactions.Any());
                }
            }

            var orderedDtos = query
                .OrderByDescending(a => a.Id)
                .Select(entity => new AssetDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Description = entity.Description,
                    Symbol = entity.Symbol,
                    Currency = entity.Currency,
                    AssetClassId = entity.AssetClassId,
                    AssetClassName = entity.AssetClass != null ? entity.AssetClass.Name : string.Empty,
                    IsActive = entity.IsActive
                })
                .ToList();

            var totalCount = orderedDtos.Count;
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            result.Value = new PagedResult<AssetDto>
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