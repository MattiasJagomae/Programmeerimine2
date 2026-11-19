using MediatR;
using Microsoft.AspNetCore.Http;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Asset
{
    public class AddFileCommand : IRequest<OperationResult>
    {
        public int AssetId { get; set; }
        public IFormFile File { get; set; }
    }
}