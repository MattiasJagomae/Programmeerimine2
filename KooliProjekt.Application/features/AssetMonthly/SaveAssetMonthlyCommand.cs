using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.features.AssetMonthly
{
    public class SaveAssetMonthlyCommand : IRequest<int>
    {
        public int Id { get; set; }
        public decimal Value { get; set; }
        public int AssetId { get; set; }
        public int PortfolioId { get; set; }
    }

    public class SaveAssetMonthlyCommandHandler : IRequestHandler<SaveAssetMonthlyCommand, int>
    {
        private readonly ApplicationDbContext _context;

        public SaveAssetMonthlyCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(SaveAssetMonthlyCommand request, CancellationToken cancellationToken)
        {
            Data.AssetMonthly entity;

            if (request.Id == 0)
            {
                entity = new Data.AssetMonthly();
                _context.AssetMonthlies.Add(entity);
            }
            else
            {
                entity = await _context.AssetMonthlies.FindAsync(new object[] { request.Id }, cancellationToken);
                if (entity == null)
                {
                    return 0;
                }
            }

            entity.Value = request.Value;
            entity.AssetId = request.AssetId > 0 ? request.AssetId : 1;
            entity.PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : 1;

            await _context.SaveChangesAsync(cancellationToken);

            return entity.Id;
        }
    }
}