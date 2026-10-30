using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Asset
{
    public class DeleteAssetCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeleteAssetCommandHandler : IRequestHandler<DeleteAssetCommand, OperationResult<Unit>>
    {
        private readonly ApplicationDbContext _context;

        public DeleteAssetCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteAssetCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Assets.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Varasid ei leitud.");
                return res;
            }

            _context.Assets.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}