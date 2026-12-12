using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Transaction
{
    public class DeleteTransactionCommand : IRequest<OperationResult>
    {
        public int Id { get; set; }
    }

    public class DeleteTransactionCommandHandler : IRequestHandler<DeleteTransactionCommand, OperationResult>
    {
        private readonly ITransactionRepository _transactionRepository;

        public DeleteTransactionCommandHandler(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<OperationResult> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _transactionRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult();
                res.AddError("Tehingut ei leitud.");
                return res;
            }

            await _transactionRepository.DeleteAsync(entity, saveChanges: true, cancellationToken);

            return new OperationResult();
        }
    }
}