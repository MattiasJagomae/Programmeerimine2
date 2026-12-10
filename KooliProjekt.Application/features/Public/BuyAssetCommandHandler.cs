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
    public class BuyAssetCommandHandler : IRequestHandler<BuyAssetCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BuyAssetCommandHandler(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<OperationResult<int>> Handle(BuyAssetCommand request, CancellationToken cancellationToken)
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
                result.AddError("Kogus peab olema suurem kui 0.");
                return result;
            }

            var portfolio = await _context.Portfolios
                .FirstOrDefaultAsync(p => p.Id == request.PortfolioId, cancellationToken);

            if (portfolio == null)
            {
                result.AddError("Portfelli ei leitud.");
                return result;
            }

            var asset = await _context.Assets
                .FirstOrDefaultAsync(a => a.Id == request.AssetId, cancellationToken);

            if (asset == null)
            {
                result.AddError("Vara ei leitud.");
                return result;
            }

            var transaction = new Transaction
            {
                PortfolioId = portfolio.Id,
                AssetId = asset.Id,
                Quantity = request.Quantity
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync(cancellationToken);

            result.Value = transaction.Id;
            return result;
        }
    }
}