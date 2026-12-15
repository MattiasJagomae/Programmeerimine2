using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.AssetClass
{
    public class GetAssetClassListQuery : IRequest<OperationResult<PagedResult<AssetClassDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string Search { get; set; }
        public string Name { get; set; }

        public int? IdFrom { get; set; }
        public int? IdTo { get; set; }
    }
}