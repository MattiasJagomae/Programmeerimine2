using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CompleteMyTransactionCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
    }
}