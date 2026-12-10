using System.Collections.Generic;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class PublicAssetDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class GetPublicAssetsQuery : IRequest<OperationResult<List<PublicAssetDto>>>
    {
    }
}