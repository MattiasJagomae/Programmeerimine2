using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.features.Transaction
{
    public class GetTransactionQuery : IRequest<OperationResult<TransactionDto>>
    {
        public int Id { get; set; }
    }
}