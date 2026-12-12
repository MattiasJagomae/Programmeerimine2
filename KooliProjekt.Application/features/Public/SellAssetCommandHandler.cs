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
    public class SellAssetCommandHandler : IRequestHandler<SellAssetCommand, OperationResult<int>>
    {
        private readonly IPortfolioRepository _portfolioRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SellAssetCommandHandler(
            IPortfolioRepository portfolioRepository,
            ITransactionRepository transactionRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _portfolioRepository = portfolioRepository;
            _transactionRepository = transactionRepository;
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

            var portfolio = await _portfolioRepository.GetByIdAsync(request.PortfolioId, cancellationToken);
            if (portfolio == null)
            {
                result.AddError("Portfelli ei leitud.");
                return result;
            }

            if (!string.IsNullOrWhiteSpace(portfolio.UserId) && portfolio.UserId != userId)
            {
                result.AddError("Sul ei ole õigust sellest portfellist vara müüa.");
                return result;
            }

            var transactions = await _transactionRepository.GetAllAsync(cancellationToken);
            var currentQuantity = transactions
                .Where(t => t.PortfolioId == request.PortfolioId && t.AssetId == request.AssetId)
                .Sum(t => t.Quantity);

            if (currentQuantity < request.Quantity)
            {
                result.AddError("Portfellis ei ole müümiseks piisavalt vara.");
                return result;
            }

            var transaction = new Transaction
            {
                PortfolioId = request.PortfolioId,
                AssetId = request.AssetId,
                Date = DateTime.UtcNow,
                Type = "Sell",
                Quantity = -Math.Abs(request.Quantity)
            };

            await _transactionRepository.AddAsync(transaction, saveChanges: true, cancellationToken);

            result.Value = transaction.Id;
            return result;
        }
    }
}