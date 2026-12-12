using MediatR;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.features.Transaction
{
    public class GetTransactionQueryHandler : IRequestHandler<GetTransactionQuery, OperationResult<TransactionDto>>
    {
        private readonly ITransactionRepository _transactionRepository;

        public GetTransactionQueryHandler(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<OperationResult<TransactionDto>> Handle(GetTransactionQuery request, CancellationToken cancellationToken)
        {
            var transaction = await _transactionRepository.GetByIdAsync(request.Id, cancellationToken);

            if (transaction == null)
            {
                var failResult = new OperationResult<TransactionDto>();
                failResult.AddError("Transaction not found");
                return failResult;
            }

            var dto = new TransactionDto
            {
                Id = transaction.Id,
                PortfolioId = transaction.PortfolioId,
                PortfolioName = transaction.Portfolio != null ? transaction.Portfolio.Name : string.Empty,
                AssetName = transaction.Asset != null ? transaction.Asset.Name : string.Empty,
                Date = transaction.Date,
                Type = transaction.Type,
                Quantity = transaction.Quantity,
                UnitPrice = transaction.UnitPrice,
                Total = transaction.Total
            };

            return new OperationResult<TransactionDto>(dto);
        }
    }
}