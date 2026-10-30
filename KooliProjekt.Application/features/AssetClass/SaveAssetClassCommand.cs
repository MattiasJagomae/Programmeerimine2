using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.AssetClass
{
    public class SaveAssetClassCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class SaveAssetClassCommandHandler : IRequestHandler<SaveAssetClassCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SaveAssetClassCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveAssetClassCommand request, CancellationToken cancellationToken)
        {
            Data.AssetClass entity;

            if (request.Id == 0)
            {
                entity = new Data.AssetClass();
                _context.AssetClasses.Add(entity);
            }
            else
            {
                entity = await _context.AssetClasses.FindAsync(new object[] { request.Id }, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Varaklassi ei leitud.");
                    return res;
                }
            }

            entity.Name = request.Name;
            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}