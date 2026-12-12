using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class TransactionRepository : BaseRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public override async Task<PagedResult<Transaction>> ListAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            int page = pageNumber < 1 ? 1 : pageNumber;
            int size = pageSize < 1 ? 10 : pageSize;

            var query = DbSet
                .AsNoTracking()
                .Include(t => t.Portfolio)
                .Include(t => t.Asset);

            int totalCount = await query.CountAsync(cancellationToken);
            var results = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return new PagedResult<Transaction>
            {
                Results = results,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = size
            };
        }

        public override async Task<Transaction> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Include(t => t.Portfolio)
                .Include(t => t.Asset)
                .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        }
    }
}