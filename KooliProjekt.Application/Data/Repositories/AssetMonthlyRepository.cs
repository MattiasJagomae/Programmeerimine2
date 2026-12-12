using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class AssetMonthlyRepository : BaseRepository<AssetMonthly>, IAssetMonthlyRepository
    {
        public AssetMonthlyRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<PagedResult<AssetMonthly>> ListAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            int page = pageNumber < 1 ? 1 : pageNumber;
            int size = pageSize < 1 ? 10 : pageSize;

            var query = DbSet
                .AsNoTracking()
                .Include(am => am.Asset);

            int totalCount = await query.CountAsync(cancellationToken);
            var results = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return new PagedResult<AssetMonthly>
            {
                Results = results,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = size
            };
        }

        public override async Task<AssetMonthly> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(am => am.Asset)
                .FirstOrDefaultAsync(am => am.Id == id, cancellationToken);
        }
    }
}