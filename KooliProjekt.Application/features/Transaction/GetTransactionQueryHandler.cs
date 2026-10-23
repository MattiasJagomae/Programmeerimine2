using MediatR;
using Microsoft.EntityFrameworkCore;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.features.Transaction
{
    public class GetTransactionQueryHandler : IRequestHandler<GetTransactionQuery, OperationResult<TransactionDto>>
    {
        private readonly ApplicationDbContext _context;

        public GetTransactionQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<TransactionDto>> Handle(GetTransactionQuery request, CancellationToken cancellationToken)
        {
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (transaction == null)
            {
                var failResult = new OperationResult<TransactionDto>();
                failResult.AddError("Transaction not found");
                return failResult;
            }

            var dto = new TransactionDto
            {
                Id = transaction.Id
            };

            return new OperationResult<TransactionDto>(dto);
        }
    }
}