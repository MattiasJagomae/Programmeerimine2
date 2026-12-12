using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class CashFlowRepository : BaseRepository<CashFlow>, ICashFlowRepository
    {
        public CashFlowRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<PagedResult<CashFlow>> ListAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            int page = pageNumber < 1 ? 1 : pageNumber;
            int size = pageSize < 1 ? 10 : pageSize;

            var query = DbSet
                .AsNoTracking()
                .Include(cf => cf.Portfolio);

            int totalCount = await query.CountAsync(cancellationToken);
            var results = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return new PagedResult<CashFlow>
            {
                Results = results,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = size
            };
        }

        public override async Task<CashFlow> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(cf => cf.Portfolio)
                .FirstOrDefaultAsync(cf => cf.Id == id, cancellationToken);
        }
    }
}