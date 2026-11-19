using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Infrastructure.Files
{
    public interface IFileClient
    {
        Task SaveFileAsync(string folder, string fileName, IFormFile file);
        Task<Stream> GetFileAsync(string folder, string fileName);
        Task DeleteFileAsync(string folder, string fileName);
    }
}