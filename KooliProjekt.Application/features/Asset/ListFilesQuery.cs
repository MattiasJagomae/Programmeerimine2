using MediatR;
using System.Collections.Generic;

namespace KooliProjekt.Application.features.Asset
{
    public class ListFilesQuery : IRequest<List<string>>
    {
        public int AssetId { get; set; }
    }
}