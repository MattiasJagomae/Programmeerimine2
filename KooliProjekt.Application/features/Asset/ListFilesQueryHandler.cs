using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Configuration;

namespace KooliProjekt.Application.features.Asset
{
    public class ListFilesQueryHandler : IRequestHandler<ListFilesQuery, List<string>>
    {
        private readonly string _filesRoot;

        public ListFilesQueryHandler(IConfiguration configuration)
        {
            _filesRoot = configuration["FilesRoot"] ?? "Files";
        }

        public Task<List<string>> Handle(ListFilesQuery request, CancellationToken cancellationToken)
        {
            var folderPath = Path.Combine(_filesRoot, $"assets_{request.AssetId}");
            if (!Directory.Exists(folderPath))
            {
                return Task.FromResult(new List<string>());
            }

            var files = Directory.GetFiles(folderPath)
                .Select(Path.GetFileName)
                .Where(name => name != null)
                .Select(name => name!)
                .ToList();

            return Task.FromResult(files);
        }
    }
}