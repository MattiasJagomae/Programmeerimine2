using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class LocalFileClient : IFileClient
    {
        private readonly string _filesRoot;

        public LocalFileClient(IConfiguration configuration)
        {
            _filesRoot = configuration["FilesRoot"] ?? "Files";
        }

        public async Task SaveFileAsync(string folder, string fileName, IFormFile file)
        {
            var targetDirectory = Path.Combine(_filesRoot, folder);
            Directory.CreateDirectory(targetDirectory);

            var filePath = Path.Combine(targetDirectory, fileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }

        public async Task<Stream> GetFileAsync(string folder, string fileName)
        {
            var filePath = Path.Combine(_filesRoot, folder, fileName);
            if (!File.Exists(filePath))
            {
                return null;
            }

            return await Task.FromResult(new FileStream(filePath, FileMode.Open, FileAccess.Read));
        }

        public async Task DeleteFileAsync(string folder, string fileName)
        {
            var filePath = Path.Combine(_filesRoot, folder, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            await Task.CompletedTask;
        }
    }
}