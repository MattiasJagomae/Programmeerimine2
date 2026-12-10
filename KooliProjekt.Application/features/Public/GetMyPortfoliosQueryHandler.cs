using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyPortfoliosQueryHandler : IRequestHandler<GetMyPortfoliosQuery, OperationResult<List<PortfolioDto>>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetMyPortfoliosQueryHandler(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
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

            // Kui Portfolio.UserId on int, kasuta: int.TryParse(userId, out var uid) ja p.UserId == uid
            result.Value = await _context.Portfolios
                .AsNoTracking()
                .Where(p => p.UserId.ToString() == userId)
                .OrderBy(p => p.Id)
                .Select(p => new PortfolioDto
                {
                    Id = p.Id,
                    Name = p.Name
                })
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}