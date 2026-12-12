using System;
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
    public class BuyAssetCommandHandler : IRequestHandler<BuyAssetCommand, OperationResult<int>>
    {
        private readonly IPortfolioRepository _portfolioRepository;
        private readonly IAssetRepository _assetRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BuyAssetCommandHandler(
            IPortfolioRepository portfolioRepository,
            IAssetRepository assetRepository,
            ITransactionRepository transactionRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _portfolioRepository = portfolioRepository;
            _assetRepository = assetRepository;
            _transactionRepository = transactionRepository;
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

            var portfolio = await _portfolioRepository.GetByIdAsync(request.PortfolioId, cancellationToken);
            if (portfolio == null)
            {
                result.AddError("Portfelli ei leitud.");
                return result;
            }

            if (!string.IsNullOrWhiteSpace(portfolio.UserId) && portfolio.UserId != userId)
            {
                result.AddError("Sul ei ole õigust sellesse portfelli vara osta.");
                return result;
            }

            var asset = await _assetRepository.GetByIdAsync(request.AssetId, cancellationToken);
            if (asset == null)
            {
                result.AddError("Vara ei leitud.");
                return result;
            }

            var transaction = new Transaction
            {
                PortfolioId = portfolio.Id,
                AssetId = asset.Id,
                Date = DateTime.UtcNow,
                Type = "Buy",
                Quantity = request.Quantity
            };

            await _transactionRepository.AddAsync(transaction, saveChanges: true, cancellationToken);

            result.Value = transaction.Id;
            return result;
        }
    }
}