using System.Threading;
using System.Threading.Tasks;
using MediatR;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Files;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Asset
{
    public class AddFileCommandHandler : IRequestHandler<AddFileCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;
        private readonly FileStore _fileStore;

        public AddFileCommandHandler(ApplicationDbContext context, FileStore fileStore)
        {
            _context = context;
            _fileStore = fileStore;
        }

        public async Task<OperationResult> Handle(AddFileCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult();

            var asset = await _context.Assets.FindAsync(new object[] { request.AssetId }, cancellationToken);
            if (asset == null)
            {
                result.AddError("Varat ei leitud.");
                return result;
            }

            var folder = $"assets_{request.AssetId}";
            var fileName = request.File.FileName;

            await _fileStore.SaveFileAsync(folder, fileName, request.File);

            return result;
        }
    }
}