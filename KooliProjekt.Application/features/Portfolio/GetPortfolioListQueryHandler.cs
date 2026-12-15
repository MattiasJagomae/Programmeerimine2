using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.Portfolio
{
    public class GetPortfolioListQueryHandler : IRequestHandler<GetPortfolioListQuery, OperationResult<PagedResult<PortfolioDto>>>
    {
        private readonly IPortfolioRepository _portfolioRepository;

        public GetPortfolioListQueryHandler(IPortfolioRepository portfolioRepository)
        {
            _portfolioRepository = portfolioRepository;
        }

        public async Task<OperationResult<PagedResult<PortfolioDto>>> Handle(GetPortfolioListQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PortfolioDto>>();
            result.Value = PagedResult<PortfolioDto>.Empty(request.PageSize);

            if (request.MinInitialValue.HasValue && request.MinInitialValue.Value < 0)
            {
                return result;
            }

            if (request.MinInitialValue.HasValue && request.MaxInitialValue.HasValue && request.MinInitialValue.Value > request.MaxInitialValue.Value)
            {
                return result;
            }

            if (request.MinCurrentValue.HasValue && request.MinCurrentValue.Value < 0)
            {
                return result;
            }

            if (request.MinCurrentValue.HasValue && request.MaxCurrentValue.HasValue && request.MinCurrentValue.Value > request.MaxCurrentValue.Value)
            {
                return result;
            }

            if (request.StartDateFrom.HasValue && request.StartDateTo.HasValue && request.StartDateFrom.Value > request.StartDateTo.Value)
            {
                return result;
            }

            var items = await _portfolioRepository.GetAllAsync(cancellationToken);
            var query = items.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var cleaned = request.Search.Trim();
                query = query.Where(p => !string.IsNullOrEmpty(p.Name) && p.Name.Contains(cleaned));
            }

            if (!string.IsNullOrWhiteSpace(request.UserId))
            {
                var cleanedUserId = request.UserId.Trim();
                query = query.Where(p => p.UserId == cleanedUserId);
            }

            if (request.MinInitialValue.HasValue)
            {
                query = query.Where(p => p.InitialValue >= request.MinInitialValue.Value);
            }

            if (request.MaxInitialValue.HasValue)
            {
                query = query.Where(p => p.InitialValue <= request.MaxInitialValue.Value);
            }

            if (request.MinCurrentValue.HasValue)
            {
                query = query.Where(p => p.CurrentValue >= request.MinCurrentValue.Value);
            }

            if (request.MaxCurrentValue.HasValue)
            {
                query = query.Where(p => p.CurrentValue <= request.MaxCurrentValue.Value);
            }

            if (request.StartDateFrom.HasValue)
            {
                query = query.Where(p => p.StartDate >= request.StartDateFrom.Value);
            }

            if (request.StartDateTo.HasValue)
            {
                query = query.Where(p => p.StartDate <= request.StartDateTo.Value);
            }

            var orderedDtos = query
                .OrderBy(p => p.Id)
                .Select(entity => new PortfolioDto
                {
                    Id = entity.Id,
                    Name = entity.Name,
                    StartDate = entity.StartDate,
                    InitialValue = entity.InitialValue,
                    CurrentValue = entity.CurrentValue,
                    UserId = entity.UserId
                })
                .ToList();

            var totalCount = orderedDtos.Count;
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            result.Value = new PagedResult<PortfolioDto>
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