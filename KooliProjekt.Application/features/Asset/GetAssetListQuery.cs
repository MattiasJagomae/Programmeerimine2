using System.Collections.Generic;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.features.Asset
{
    public class GetAssetListQuery : IRequest<List<AssetDto>>
    {
    }
}