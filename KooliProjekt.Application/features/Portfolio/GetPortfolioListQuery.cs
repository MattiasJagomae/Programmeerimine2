using System;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.Portfolio
{
    public class GetPortfolioListQuery : IRequest<OperationResult<PagedResult<PortfolioDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string Search { get; set; }
        public string UserId { get; set; }

        public decimal? MinInitialValue { get; set; }
        public decimal? MaxInitialValue { get; set; }
        public decimal? MinCurrentValue { get; set; }
        public decimal? MaxCurrentValue { get; set; }

        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
    }
}