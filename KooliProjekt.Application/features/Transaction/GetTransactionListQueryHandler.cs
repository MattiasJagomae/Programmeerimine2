using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.Transaction
{
    public class GetTransactionListQueryHandler : IRequestHandler<GetTransactionListQuery, OperationResult<PagedResult<TransactionDto>>>
    {
        private readonly ITransactionRepository _transactionRepository;

        public GetTransactionListQueryHandler(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<OperationResult<PagedResult<TransactionDto>>> Handle(GetTransactionListQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TransactionDto>>();
            result.Value = PagedResult<TransactionDto>.Empty(request.PageSize);

            if (request.PortfolioId.HasValue && request.PortfolioId.Value <= 0)
            {
                return result;
            }

            if (request.DateFrom.HasValue && request.DateTo.HasValue && request.DateFrom.Value > request.DateTo.Value)
            {
                return result;
            }

            if (request.MinTotal.HasValue && request.MinTotal.Value < 0)
            {
                return result;
            }

            if (request.MinTotal.HasValue && request.MaxTotal.HasValue && request.MinTotal.Value > request.MaxTotal.Value)
            {
                return result;
            }

            var allTransactions = await _transactionRepository.GetAllAsync(cancellationToken);
            var query = allTransactions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.UserId))
            {
                var cleanedUserId = request.UserId.Trim();
                query = query.Where(t => t.Portfolio != null && t.Portfolio.UserId == cleanedUserId);
            }

            if (request.PortfolioId.HasValue)
            {
                query = query.Where(t => t.PortfolioId == request.PortfolioId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                var cleanedType = request.Type.Trim();
                query = query.Where(t => !string.IsNullOrEmpty(t.Type) && t.Type == cleanedType);
            }

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var cleaned = request.Search.Trim();
                query = query.Where(t =>
                    (t.Portfolio != null && !string.IsNullOrEmpty(t.Portfolio.Name) && t.Portfolio.Name.Contains(cleaned)) ||
                    (t.Asset != null && !string.IsNullOrEmpty(t.Asset.Name) && t.Asset.Name.Contains(cleaned)));
            }

            if (request.DateFrom.HasValue)
            {
                query = query.Where(t => t.Date >= request.DateFrom.Value);
            }

            if (request.DateTo.HasValue)
            {
                query = query.Where(t => t.Date <= request.DateTo.Value);
            }

            if (request.MinTotal.HasValue)
            {
                query = query.Where(t => t.Total >= request.MinTotal.Value);
            }

            if (request.MaxTotal.HasValue)
            {
                query = query.Where(t => t.Total <= request.MaxTotal.Value);
            }

            var orderedDtos = query
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id)
                .Select(t => new TransactionDto
                {
                    Id = t.Id,
                    PortfolioId = t.PortfolioId,
                    PortfolioName = t.Portfolio != null ? t.Portfolio.Name : string.Empty,
                    AssetName = t.Asset != null ? t.Asset.Name : string.Empty,
                    Date = t.Date,
                    Type = t.Type,
                    Quantity = t.Quantity,
                    UnitPrice = t.UnitPrice,
                    Total = t.Total
                })
                .ToList();

            int totalCount = orderedDtos.Count;
            int page = request.Page < 1 ? 1 : request.Page;
            int pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            result.Value = new PagedResult<TransactionDto>
            {
                Results = orderedDtos.Skip((page - 1) * pageSize).Take(pageSize).ToList(),
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return result;
        }
    }
}