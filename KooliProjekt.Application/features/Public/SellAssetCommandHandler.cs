using System;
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
    public class SellAssetCommandHandler : IRequestHandler<SellAssetCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SellAssetCommandHandler(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<OperationResult<int>> Handle(SellAssetCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                result.AddError("Kasutaja ei ole tuvastatud.");
                return result;
            }

            if (request.Quantity <= 0)
            {
                result.AddError("Müüdava vara kogus peab olema suurem kui 0.");
                return result;
            }

            var portfolioExists = await _context.Portfolios
                .AnyAsync(p => p.Id == request.PortfolioId, cancellationToken);

            if (!portfolioExists)
            {
                result.AddError("Portfelli ei leitud.");
                return result;
            }

            var currentQuantity = await _context.Transactions
                .Where(t => t.PortfolioId == request.PortfolioId && t.AssetId == request.AssetId)
                .SumAsync(t => (decimal?)t.Quantity, cancellationToken) ?? 0m;

            if (currentQuantity < request.Quantity)
            {
                result.AddError("Portfellis ei ole müümiseks piisavalt vara.");
                return result;
            }

            var transaction = new Transaction
            {
                PortfolioId = request.PortfolioId,
                AssetId = request.AssetId,
                Quantity = -Math.Abs(request.Quantity)
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync(cancellationToken);

            result.Value = transaction.Id;
            return result;
        }
    }
}