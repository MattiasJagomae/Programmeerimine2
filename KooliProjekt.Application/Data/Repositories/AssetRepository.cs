using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class AssetRepository : BaseRepository<Asset>, IAssetRepository
    {
        public AssetRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<PagedResult<Asset>> ListAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            int page = pageNumber < 1 ? 1 : pageNumber;
            int size = pageSize < 1 ? 10 : pageSize;

            var query = DbSet
                .AsNoTracking()
                .Include(a => a.AssetClass);

            int totalCount = await query.CountAsync(cancellationToken);
            var results = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return new PagedResult<Asset>
            {
                Results = results,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = size
            };
        }

        public override async Task<Asset> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(a => a.AssetClass)
                .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
        }
    }
}