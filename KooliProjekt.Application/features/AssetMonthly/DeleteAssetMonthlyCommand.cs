using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class DeleteAssetMonthlyCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeleteAssetMonthlyCommandHandler : IRequestHandler<DeleteAssetMonthlyCommand, OperationResult<Unit>>
    {
        private readonly ApplicationDbContext _context;

        public DeleteAssetMonthlyCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteAssetMonthlyCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.AssetMonthlies.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Kuuandmeid ei leitud.");
                return res;
            }

            _context.AssetMonthlies.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}