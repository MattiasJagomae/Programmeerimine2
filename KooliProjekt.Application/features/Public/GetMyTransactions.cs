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
    public record GetMyTransactionsQuery(string UserId, int Page, int PageSize) : IRequest<PagedResult<TransactionDto>>;

    public class TransactionDto
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }
        public string PortfolioName { get; set; }
        public string AssetName { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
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
          
            var query = _context.Transactions
                .Include(t => t.Portfolio)
                .Include(t => t.Asset)
                .Where(t => t.Portfolio != null && t.Portfolio.UserId == request.UserId);

            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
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
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount,
                Results = items
            };
        }
    }
}