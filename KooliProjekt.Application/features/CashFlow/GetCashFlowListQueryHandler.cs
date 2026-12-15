using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.CashFlow
{
    public class GetCashFlowListQueryHandler : IRequestHandler<GetCashFlowListQuery, OperationResult<PagedResult<CashFlowDto>>>
    {
        private readonly ICashFlowRepository _cashFlowRepository;

        public GetCashFlowListQueryHandler(ICashFlowRepository cashFlowRepository)
        {
            _cashFlowRepository = cashFlowRepository;
        }

        public async Task<OperationResult<PagedResult<CashFlowDto>>> Handle(GetCashFlowListQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<CashFlowDto>>();
            result.Value = PagedResult<CashFlowDto>.Empty(request.PageSize);

            if (request.PortfolioId.HasValue && request.PortfolioId.Value <= 0)
            {
                return result;
            }

            if (request.MinAmount.HasValue && request.MaxAmount.HasValue && request.MinAmount.Value > request.MaxAmount.Value)
            {
                return result;
            }

            if (request.DateFrom.HasValue && request.DateTo.HasValue && request.DateFrom.Value > request.DateTo.Value)
            {
                return result;
            }

            var items = await _cashFlowRepository.GetAllAsync(cancellationToken);
            var query = items.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var cleaned = request.Search.Trim();
                query = query.Where(cf =>
                    (!string.IsNullOrEmpty(cf.Description) && cf.Description.Contains(cleaned)) ||
                    (!string.IsNullOrEmpty(cf.Type) && cf.Type.Contains(cleaned)));
            }

            if (request.PortfolioId.HasValue)
            {
                query = query.Where(cf => cf.PortfolioId == request.PortfolioId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                var cleanedType = request.Type.Trim();
                query = query.Where(cf => !string.IsNullOrEmpty(cf.Type) && cf.Type == cleanedType);
            }

            if (request.MinAmount.HasValue)
            {
                query = query.Where(cf => cf.Amount >= request.MinAmount.Value);
            }

            if (request.MaxAmount.HasValue)
            {
                query = query.Where(cf => cf.Amount <= request.MaxAmount.Value);
            }

            if (request.DateFrom.HasValue)
            {
                query = query.Where(cf => cf.Date >= request.DateFrom.Value);
            }

            if (request.DateTo.HasValue)
            {
                query = query.Where(cf => cf.Date <= request.DateTo.Value);
            }

            var orderedDtos = query
                .OrderByDescending(cf => cf.Date)
                .ThenByDescending(cf => cf.Id)
                .Select(entity => new CashFlowDto
                {
                    Id = entity.Id,
                    PortfolioId = entity.PortfolioId,
                    Amount = entity.Amount,
                    Type = entity.Type,
                    Description = entity.Description,
                    Date = entity.Date
                })
                .ToList();

            var totalCount = orderedDtos.Count;
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            result.Value = new PagedResult<CashFlowDto>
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