using MediatR;
using System.Collections.Generic;
using KooliProjekt.Application.Dto;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class GetAssetMonthlyListQuery : IRequest<List<AssetMonthlyDto>>
    {
    }
}