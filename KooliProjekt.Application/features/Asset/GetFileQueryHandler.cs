using KooliProjekt.Application.Infrastructure.Files;
using MediatR;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.features.Asset
{
    public class GetFileQueryHandler : IRequestHandler<GetFileQuery, Stream>
    {
        private readonly FileStore _fileStore;

        public GetFileQueryHandler(FileStore fileStore)
        {
            _fileStore = fileStore;
        }

        public async Task<Stream> Handle(GetFileQuery request, CancellationToken cancellationToken)
        {
            var folder = $"assets_{request.AssetId}";
            return await _fileStore.GetFileAsync(folder, request.FileName);
        }
    }
}