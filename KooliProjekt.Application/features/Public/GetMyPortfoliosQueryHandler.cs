using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyPortfoliosQueryHandler : IRequestHandler<GetMyPortfoliosQuery, OperationResult<PagedResult<PortfolioDto>>>
    {
        private readonly IPortfolioRepository _portfolioRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetMyPortfoliosQueryHandler(
            IPortfolioRepository portfolioRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _portfolioRepository = portfolioRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<OperationResult<PagedResult<PortfolioDto>>> Handle(GetMyPortfoliosQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<PortfolioDto>>();

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                result.AddError("Kasutaja ei ole tuvastatud.");
                result.Value = PagedResult<PortfolioDto>.Empty(request.PageSize);
                return result;
            }

            result.Value = PagedResult<PortfolioDto>.Empty(request.PageSize);

            if (request.MinInitialValue.HasValue && request.MinInitialValue.Value < 0)
            {
                return result;
            }

            if (request.StartDateFrom.HasValue && request.StartDateTo.HasValue && request.StartDateFrom.Value > request.StartDateTo.Value)
            {
                return result;
            }

            var portfolios = await _portfolioRepository.GetAllAsync(cancellationToken);
            var query = portfolios.Where(p => p.UserId == userId).AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var cleaned = request.Search.Trim();
                query = query.Where(p => !string.IsNullOrEmpty(p.Name) && p.Name.Contains(cleaned));
            }

            if (request.MinInitialValue.HasValue)
            {
                query = query.Where(p => p.InitialValue >= request.MinInitialValue.Value);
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
                .Select(p => new PortfolioDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    StartDate = p.StartDate,
                    InitialValue = p.InitialValue,
                    CurrentValue = p.CurrentValue,
                    UserId = p.UserId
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