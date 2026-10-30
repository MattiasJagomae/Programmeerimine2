using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.AssetClass
{
    public class DeleteAssetClassCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeleteAssetClassCommandHandler : IRequestHandler<DeleteAssetClassCommand, OperationResult<Unit>>
    {
        private readonly ApplicationDbContext _context;

        public DeleteAssetClassCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteAssetClassCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.AssetClasses.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Varaklassi ei leitud.");
                return res;
            }

            _context.AssetClasses.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}