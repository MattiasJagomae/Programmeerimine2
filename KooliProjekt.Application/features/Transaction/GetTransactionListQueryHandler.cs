using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using KooliProjekt.Application.Infrastructure.Paging;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.features.Transaction
{
    public class GetTransactionListQueryHandler : IRequestHandler<GetTransactionListQuery, OperationResult<PagedResult<TransactionDto>>>
    {
        private readonly ApplicationDbContext _context;

        public GetTransactionListQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<PagedResult<TransactionDto>>> Handle(GetTransactionListQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Transactions.AsQueryable();

            int page = request.Page < 1 ? 1 : request.Page;
            int pageSize = request.PageSize < 1 ? 10 : request.PageSize;

            int totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(t => new TransactionDto
                {
                    Id = t.Id
                   
                })
                .ToListAsync(cancellationToken);

            var pagedResult = new PagedResult<TransactionDto>
            {
                Results = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };

            return new OperationResult<PagedResult<TransactionDto>>(pagedResult);
        }
    }
}