using MediatR;
using System.IO;

namespace KooliProjekt.Application.features.Asset
{
    public class GetFileQuery : IRequest<Stream>
    {
        public int AssetId { get; set; }
        public string FileName { get; set; }
    }
}