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
    public class CreateMyPortfolioCommandHandler : IRequestHandler<CreateMyPortfolioCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CreateMyPortfolioCommandHandler(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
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

            var exists = await _context.Portfolios
                .AnyAsync(p => p.Name == request.Name, cancellationToken);

            if (exists)
            {
                result.AddError("Sellise nimega portfell on juba olemas.");
                return result;
            }

            var portfolio = new Portfolio
            {
                Name = request.Name.Trim()
            };

            _context.Portfolios.Add(portfolio);
            await _context.SaveChangesAsync(cancellationToken);

            result.Value = portfolio.Id;
            return result;
        }
    }
}