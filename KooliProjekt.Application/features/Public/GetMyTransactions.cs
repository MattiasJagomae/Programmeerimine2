using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.Application.Features.Public.GetMyTransactions
{
    public class GetMyTransactionsQuery : IRequest<OperationResult<PagedResult<TransactionDto>>>
    {
        public string UserId { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? PortfolioId { get; set; }
        public string Type { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? MinTotal { get; set; }
    }

    public class GetMyTransactionsQueryHandler : IRequestHandler<GetMyTransactionsQuery, OperationResult<PagedResult<TransactionDto>>>
    {
        private readonly ITransactionRepository _transactionRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetMyTransactionsQueryHandler(
            ITransactionRepository transactionRepository,
            IHttpContextAccessor httpContextAccessor)
        {
            _transactionRepository = transactionRepository;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<OperationResult<PagedResult<TransactionDto>>> Handle(GetMyTransactionsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<TransactionDto>>();
            result.Value = PagedResult<TransactionDto>.Empty(request.PageSize);

            var userId = !string.IsNullOrWhiteSpace(request.UserId)
                ? request.UserId
                : _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
            {
                return result;
            }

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

            var allTransactions = await _transactionRepository.GetAllAsync(cancellationToken);
            var query = allTransactions
                .Where(t => t.Portfolio != null && t.Portfolio.UserId == userId)
                .AsQueryable();

            if (request.PortfolioId.HasValue)
            {
                query = query.Where(t => t.PortfolioId == request.PortfolioId.Value);
            }

            if (!string.IsNullOrWhiteSpace(request.Type))
            {
                var cleanedType = request.Type.Trim();
                query = query.Where(t => !string.IsNullOrEmpty(t.Type) && t.Type == cleanedType);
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

            var orderedDtos = query
                .OrderByDescending(t => t.Id)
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
                PageNumber = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return result;
        }
    }
}