using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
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
        private readonly ApplicationDbContext _context;

        public SaveAssetCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveAssetCommand request, CancellationToken cancellationToken)
        {
            Data.Asset entity;

            if (request.Id == 0)
            {
                entity = new Data.Asset();
                _context.Assets.Add(entity);
            }
            else
            {
                entity = await _context.Assets.FindAsync(new object[] { request.Id }, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Varasid ei leitud.");
                    return res;
                }
            }

            entity.Name = request.Name;
            entity.AssetClassId = request.AssetClassId;
            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}