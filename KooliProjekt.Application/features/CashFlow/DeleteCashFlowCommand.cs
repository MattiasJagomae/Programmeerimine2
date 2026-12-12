using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.CashFlow
{
    public class DeleteCashFlowCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeleteCashFlowCommandHandler : IRequestHandler<DeleteCashFlowCommand, OperationResult<Unit>>
    {
        private readonly ICashFlowRepository _cashFlowRepository;

        public DeleteCashFlowCommandHandler(ICashFlowRepository cashFlowRepository)
        {
            _cashFlowRepository = cashFlowRepository;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteCashFlowCommand request, CancellationToken cancellationToken)
        {
            var entity = await _cashFlowRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Raha voogu ei leitud.");
                return res;
            }

            await _cashFlowRepository.DeleteAsync(entity, saveChanges: true, cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}