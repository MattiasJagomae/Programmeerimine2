using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class DeleteAssetMonthlyCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeleteAssetMonthlyCommandHandler : IRequestHandler<DeleteAssetMonthlyCommand, OperationResult<Unit>>
    {
        private readonly IAssetMonthlyRepository _assetMonthlyRepository;

        public DeleteAssetMonthlyCommandHandler(IAssetMonthlyRepository assetMonthlyRepository)
        {
            _assetMonthlyRepository = assetMonthlyRepository;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteAssetMonthlyCommand request, CancellationToken cancellationToken)
        {
            var entity = await _assetMonthlyRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Kuuandmeid ei leitud.");
                return res;
            }

            await _assetMonthlyRepository.DeleteAsync(entity, saveChanges: true, cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}