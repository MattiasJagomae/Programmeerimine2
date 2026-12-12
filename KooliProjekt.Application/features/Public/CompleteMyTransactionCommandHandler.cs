using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.Application.Features.Public
{
    public class CompleteMyTransactionCommandHandler : IRequestHandler<CompleteMyTransactionCommand, OperationResult<int>>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IPortfolioRepository _portfolioRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CompleteMyTransactionCommandHandler(
            ITransactionRepository transactionRepository,
            IPortfolioRepository portfolioRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _transactionRepository = transactionRepository;
            _portfolioRepository = portfolioRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<OperationResult<int>> Handle(CompleteMyTransactionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                result.AddError("Kasutaja ei ole tuvastatud.");
                return result;
            }

            var transaction = await _transactionRepository.GetByIdAsync(request.Id, cancellationToken);
            if (transaction == null)
            {
                result.AddError("Tehingut ei leitud.");
                return result;
            }

            var portfolio = transaction.Portfolio ?? await _portfolioRepository.GetByIdAsync(transaction.PortfolioId, cancellationToken);
            var ownerId = portfolio?.UserId;
            if (string.IsNullOrWhiteSpace(ownerId) || ownerId != userId)
            {
                result.AddError("Sul ei ole õigust seda tehingut lõpetada.");
                return result;
            }

            await _transactionRepository.UpdateAsync(transaction, saveChanges: true, cancellationToken);

            result.Value = transaction.Id;
            return result;
        }
    }
}