using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.AssetClass
{
    public class DeleteAssetClassCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeleteAssetClassCommandHandler : IRequestHandler<DeleteAssetClassCommand, OperationResult<Unit>>
    {
        private readonly IAssetClassRepository _assetClassRepository;

        public DeleteAssetClassCommandHandler(IAssetClassRepository assetClassRepository)
        {
            _assetClassRepository = assetClassRepository;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteAssetClassCommand request, CancellationToken cancellationToken)
        {
            var entity = await _assetClassRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Varaklassi ei leitud.");
                return res;
            }

            await _assetClassRepository.DeleteAsync(entity, saveChanges: true, cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}