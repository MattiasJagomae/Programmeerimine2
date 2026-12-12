using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.AssetClass
{
    public class SaveAssetClassCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class SaveAssetClassCommandHandler : IRequestHandler<SaveAssetClassCommand, OperationResult<int>>
    {
        private readonly IAssetClassRepository _assetClassRepository;

        public SaveAssetClassCommandHandler(IAssetClassRepository assetClassRepository)
        {
            _assetClassRepository = assetClassRepository;
        }

        public async Task<OperationResult<int>> Handle(SaveAssetClassCommand request, CancellationToken cancellationToken)
        {
            Data.AssetClass entity;

            if (request.Id == 0)
            {
                entity = new Data.AssetClass
                {
                    Name = request.Name,
                    Description = request.Description
                };

                await _assetClassRepository.AddAsync(entity, saveChanges: true, cancellationToken);
            }
            else
            {
                entity = await _assetClassRepository.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Varaklassi ei leitud.");
                    return res;
                }

                entity.Name = request.Name;
                entity.Description = request.Description;
                await _assetClassRepository.UpdateAsync(entity, saveChanges: true, cancellationToken);
            }

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}