using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.Transaction
{
    public class GetTransactionListQuery : IRequest<OperationResult<PagedResult<TransactionDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string Search { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int? PortfolioId { get; set; }
        public string Type { get; set; }

        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public decimal? MinTotal { get; set; }
        public decimal? MaxTotal { get; set; }
    }
}