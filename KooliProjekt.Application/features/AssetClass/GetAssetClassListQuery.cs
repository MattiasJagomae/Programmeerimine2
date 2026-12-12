using System.Collections.Generic;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.features.AssetClass
{
    public class GetAssetClassListQuery : IRequest<List<AssetClassDto>>
    {
    }
}