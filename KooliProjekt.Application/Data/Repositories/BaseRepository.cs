using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly ApplicationDbContext DbContext;
        protected readonly DbSet<T> DbSet;

        public BaseRepository(ApplicationDbContext dbContext)
        {
            DbContext = dbContext;
            DbSet = dbContext.Set<T>();
        }

        public virtual async Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await DbSet.FindAsync(new object[] { id }, cancellationToken);
        }

        public virtual async Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await DbSet.ToListAsync(cancellationToken);
        }

        public virtual async Task<PagedResult<T>> ListAsync(
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken = default)
        {
            int page = pageNumber < 1 ? 1 : pageNumber;
            int size = pageSize < 1 ? 10 : pageSize;

            var query = DbSet.AsNoTracking();
            int totalCount = await query.CountAsync(cancellationToken);
            var results = await query
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(cancellationToken);

            return new PagedResult<T>
            {
                Results = results,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = size
            };
        }

        public virtual async Task AddAsync(T entity, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            await DbSet.AddAsync(entity, cancellationToken);
            if (saveChanges)
            {
                await DbContext.SaveChangesAsync(cancellationToken);
            }
        }

        public virtual async Task UpdateAsync(T entity, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            DbSet.Update(entity);
            if (saveChanges)
            {
                await DbContext.SaveChangesAsync(cancellationToken);
            }
        }

        public virtual async Task DeleteAsync(T entity, bool saveChanges = true, CancellationToken cancellationToken = default)
        {
            DbSet.Remove(entity);
            if (saveChanges)
            {
                await DbContext.SaveChangesAsync(cancellationToken);
            }
        }

        public virtual async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await DbContext.SaveChangesAsync(cancellationToken);
        }
    }
}