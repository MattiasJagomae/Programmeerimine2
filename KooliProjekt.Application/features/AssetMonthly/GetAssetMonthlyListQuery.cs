using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class GetAssetMonthlyListQuery : IRequest<OperationResult<PagedResult<AssetMonthlyDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public int? PortfolioId { get; set; }
        public int? AssetId { get; set; }
        public int? Year { get; set; }
        public int? Month { get; set; }

        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
    }
}