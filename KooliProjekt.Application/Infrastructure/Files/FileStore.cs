using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public class FileStore
    {
        private readonly IFileClient _fileClient;

        public FileStore(IFileClient fileClient)
        {
            _fileClient = fileClient;
        }

        public async Task SaveFileAsync(string folder, string fileName, Microsoft.AspNetCore.Http.IFormFile file)
        {
            await _fileClient.SaveFileAsync(folder, fileName, file);
        }

        public async Task<Stream> GetFileAsync(string folder, string fileName)
        {
            return await _fileClient.GetFileAsync(folder, fileName);
        }

        public async Task DeleteFileAsync(string folder, string fileName)
        {
            await _fileClient.DeleteFileAsync(folder, fileName);
        }
    }
}