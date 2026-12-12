using KooliProjekt.Application.Dto;
using MediatR;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class GetAssetMonthlyQuery : IRequest<AssetMonthlyDto>
    {
        public int Id { get; set; }
    }
}