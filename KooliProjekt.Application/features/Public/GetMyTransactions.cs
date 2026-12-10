using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Public.GetMyTransactions
{
    public record GetMyTransactionsQuery(string UserId, int Page = 1, int PageSize = 10) : IRequest<PagedResult<TransactionDto>>;

    public class TransactionDto
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }
        public string PortfolioName { get; set; } = string.Empty;
        public string AssetName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Type { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total => Quantity * UnitPrice;
    }

    public class PagedResult<T>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public List<T> Results { get; set; } = new();
    }

    public class GetMyTransactionsQueryHandler : IRequestHandler<GetMyTransactionsQuery, PagedResult<TransactionDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetMyTransactionsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<TransactionDto>> Handle(GetMyTransactionsQuery request, CancellationToken cancellationToken)
        {
            int page = request.Page < 1 ? 1 : request.Page;
            int pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            var query = _context.Transactions
                .AsNoTracking()
                .Include(t => t.Portfolio)
                .Include(t => t.Asset)
                .Where(t => !string.IsNullOrWhiteSpace(request.UserId)
                            && t.Portfolio != null
                            && t.Portfolio.UserId == request.UserId);

            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(t => t.Id)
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
                    UnitPrice = t.UnitPrice
                })
                .ToListAsync(cancellationToken);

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