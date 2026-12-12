using MediatR;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Transaction
{
    public class GetTransactionListQuery : IRequest<OperationResult<PagedResult<TransactionDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string UserId { get; set; } = string.Empty;
    }
}