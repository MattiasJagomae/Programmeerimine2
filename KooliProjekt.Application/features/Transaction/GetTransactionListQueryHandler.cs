using MediatR;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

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
            var allTransactions = await _transactionRepository.GetAllAsync(cancellationToken);

            var filtered = allTransactions.AsEnumerable();

            if (!string.IsNullOrEmpty(request.UserId))
            {
                filtered = filtered.Where(t => t.Portfolio != null && t.Portfolio.UserId == request.UserId);
            }

            var ordered = filtered.ToList();
            int totalCount = ordered.Count;

            int page = request.Page < 1 ? 1 : request.Page;
            int pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            var items = ordered
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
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

            var pagedResult = new PagedResult<TransactionDto>
            {
                Results = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return new OperationResult<PagedResult<TransactionDto>>(pagedResult);
        }
    }
}