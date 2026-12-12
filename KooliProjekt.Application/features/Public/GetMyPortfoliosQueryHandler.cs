using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyPortfoliosQueryHandler : IRequestHandler<GetMyPortfoliosQuery, OperationResult<List<PortfolioDto>>>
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

        public async Task<OperationResult<List<PortfolioDto>>> Handle(GetMyPortfoliosQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<List<PortfolioDto>>();

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                result.AddError("Kasutaja ei ole tuvastatud.");
                return result;
            }

            var portfolios = await _portfolioRepository.GetAllAsync(cancellationToken);

            result.Value = portfolios
                .Where(p => p.UserId == userId)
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

            return result;
        }
    }
}