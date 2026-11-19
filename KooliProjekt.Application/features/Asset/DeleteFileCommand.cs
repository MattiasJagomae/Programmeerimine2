using MediatR;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Asset
{
    public class DeleteFileCommand : IRequest<OperationResult>
    {
        public int AssetId { get; set; }
        public string FileName { get; set; }
    }
}