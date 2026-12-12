using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.features.AssetClass
{
    public class GetAssetClassQuery : IRequest<AssetClassDto>
    {
        public int Id { get; set; }
    }
}