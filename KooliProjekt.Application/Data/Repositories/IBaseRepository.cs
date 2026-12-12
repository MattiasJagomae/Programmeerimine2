using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Paging;

namespace KooliProjekt.Application.Data.Repositories
{
	public interface IBaseRepository<T> where T : class
	{
		Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default);
		Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
		Task<PagedResult<T>> ListAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default);
		Task AddAsync(T entity, bool saveChanges = true, CancellationToken cancellationToken = default);
		Task UpdateAsync(T entity, bool saveChanges = true, CancellationToken cancellationToken = default);
		Task DeleteAsync(T entity, bool saveChanges = true, CancellationToken cancellationToken = default);
		Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
	}
}