using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;

namespace KooliProjekt.Application.Features.Public.GetMyTransactions
{
    public record GetMyTransactionsQuery(string UserId, int Page = 1, int PageSize = 10) : IRequest<PagedResult<TransactionDto>>;

    public class PagedResult<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public List<T> Results { get; set; } = new();
    }

    public class GetMyTransactionsQueryHandler : IRequestHandler<GetMyTransactionsQuery, PagedResult<TransactionDto>>
    {
        private readonly ITransactionRepository _transactionRepository;

        public GetMyTransactionsQueryHandler(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<PagedResult<TransactionDto>> Handle(GetMyTransactionsQuery request, CancellationToken cancellationToken)
        {
            int page = request.Page < 1 ? 1 : request.Page;
            int pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            var allTransactions = await _transactionRepository.GetAllAsync(cancellationToken);

            var filtered = allTransactions
                .Where(t => !string.IsNullOrWhiteSpace(request.UserId)
                            && t.Portfolio != null
                            && t.Portfolio.UserId == request.UserId)
                .OrderByDescending(t => t.Id)
                .ToList();

            int totalCount = filtered.Count;

            var items = filtered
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

            return new PagedResult<TransactionDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Results = items
            };
        }
    }
}