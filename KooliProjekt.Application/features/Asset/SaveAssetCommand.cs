using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Asset
{
    public class SaveAssetCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int AssetClassId { get; set; }
    }

    public class SaveAssetCommandHandler : IRequestHandler<SaveAssetCommand, OperationResult<int>>
    {
        private readonly IAssetRepository _assetRepository;

        public SaveAssetCommandHandler(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        public async Task<OperationResult<int>> Handle(SaveAssetCommand request, CancellationToken cancellationToken)
        {
            Data.Asset entity;

            if (request.Id == 0)
            {
                entity = new Data.Asset
                {
                    Name = request.Name,
                    AssetClassId = request.AssetClassId
                };
                await _assetRepository.AddAsync(entity, saveChanges: true, cancellationToken);
            }
            else
            {
                entity = await _assetRepository.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Varasid ei leitud.");
                    return res;
                }

                entity.Name = request.Name;
                entity.AssetClassId = request.AssetClassId;
                await _assetRepository.UpdateAsync(entity, saveChanges: true, cancellationToken);
            }

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}