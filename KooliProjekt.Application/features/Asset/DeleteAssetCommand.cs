using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Asset
{
    public class DeleteAssetCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeleteAssetCommandHandler : IRequestHandler<DeleteAssetCommand, OperationResult<Unit>>
    {
        private readonly IAssetRepository _assetRepository;

        public DeleteAssetCommandHandler(IAssetRepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteAssetCommand request, CancellationToken cancellationToken)
        {
            var entity = await _assetRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Varasid ei leitud.");
                return res;
            }

            await _assetRepository.DeleteAsync(entity, saveChanges: true, cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}