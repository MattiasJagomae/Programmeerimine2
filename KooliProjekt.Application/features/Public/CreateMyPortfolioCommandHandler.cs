using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.Application.Features.Public
{
    public class CreateMyPortfolioCommandHandler : IRequestHandler<CreateMyPortfolioCommand, OperationResult<int>>
    {
        private readonly IPortfolioRepository _portfolioRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CreateMyPortfolioCommandHandler(
            IPortfolioRepository portfolioRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _portfolioRepository = portfolioRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<OperationResult<int>> Handle(CreateMyPortfolioCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                result.AddError("Kasutaja ei ole tuvastatud.");
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.Name))
            {
                result.AddError("Portfelli nimi on kohustuslik.");
                return result;
            }

            var trimmedName = request.Name.Trim();
            var allPortfolios = await _portfolioRepository.GetAllAsync(cancellationToken);
            var exists = allPortfolios.Any(p => p.Name == trimmedName);

            if (exists)
            {
                result.AddError("Sellise nimega portfell on juba olemas.");
                return result;
            }

            var portfolio = new Portfolio
            {
                Name = trimmedName,
                StartDate = DateTime.UtcNow,
                UserId = userId
            };

            await _portfolioRepository.AddAsync(portfolio, saveChanges: true, cancellationToken);

            result.Value = portfolio.Id;
            return result;
        }
    }
}