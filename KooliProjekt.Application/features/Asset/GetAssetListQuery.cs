using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.Asset
{
    public class GetAssetListQuery : IRequest<OperationResult<PagedResult<AssetDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string Search { get; set; }
        public string Currency { get; set; }
        public int? AssetClassId { get; set; }

        public int? IdFrom { get; set; }
        public int? IdTo { get; set; }

        public bool? IsActive { get; set; }
        public bool? HasTransactions { get; set; }
    }
}