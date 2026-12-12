using System.Collections.Generic;
using KooliProjekt.Application.DTOs;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicAssetsQuery : IRequest<OperationResult<List<AssetDto>>>
    {
    }
}