using System.Threading;
using System.Threading.Tasks;
using MediatR;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Asset
{
    public class DeleteFileCommandHandler : IRequestHandler<DeleteFileCommand, OperationResult>
    {
        private readonly FileStore _fileStore;

        public DeleteFileCommandHandler(FileStore fileStore)
        {
            _fileStore = fileStore;
        }

        public async Task<OperationResult> Handle(DeleteFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            var folder = $"assets_{request.AssetId}";
            await _fileStore.DeleteFileAsync(folder, request.FileName);
            return result;
        }
    }
}