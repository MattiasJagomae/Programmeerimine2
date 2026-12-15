using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.AssetClass
{
    public class GetAssetClassListQueryHandler : IRequestHandler<GetAssetClassListQuery, OperationResult<PagedResult<AssetClassDto>>>
    {
        private readonly IAssetClassRepository _assetClassRepository;

        public GetAssetClassListQueryHandler(IAssetClassRepository assetClassRepository)
        {
            _assetClassRepository = assetClassRepository;
        }

        public async Task<OperationResult<PagedResult<AssetClassDto>>> Handle(GetAssetClassListQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AssetClassDto>>();
            result.Value = PagedResult<AssetClassDto>.Empty(request.PageSize);

            if (request.IdFrom.HasValue && request.IdFrom.Value <= 0)
            {
                return result;
            }

            if (request.IdFrom.HasValue && request.IdTo.HasValue && request.IdFrom.Value > request.IdTo.Value)
            {
                return result;
            }

            var items = await _assetClassRepository.GetAllAsync(cancellationToken);
            var query = items.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var cleaned = request.Search.Trim();
                query = query.Where(ac =>
                    (!string.IsNullOrEmpty(ac.Name) && ac.Name.Contains(cleaned)) ||
                    (!string.IsNullOrEmpty(ac.Description) && ac.Description.Contains(cleaned)));
            }

            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                var cleanedName = request.Name.Trim();
                query = query.Where(ac => !string.IsNullOrEmpty(ac.Name) && ac.Name == cleanedName);
            }

            if (request.IdFrom.HasValue)
            {
                query = query.Where(ac => ac.Id >= request.IdFrom.Value);
            }

            if (request.IdTo.HasValue)
            {
                query = query.Where(ac => ac.Id <= request.IdTo.Value);
            }

            var orderedDtos = query
                .OrderBy(ac => ac.Id)
                .Select(entity => new AssetClassDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    Description = entity.Description
                })
                .ToList();

            var totalCount = orderedDtos.Count;
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            result.Value = new PagedResult<AssetClassDto>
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