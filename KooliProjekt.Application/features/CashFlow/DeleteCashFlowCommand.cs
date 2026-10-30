using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.CashFlow
{
    public class DeleteCashFlowCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeleteCashFlowCommandHandler : IRequestHandler<DeleteCashFlowCommand, OperationResult<Unit>>
    {
        private readonly ApplicationDbContext _context;

        public DeleteCashFlowCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<Unit>> Handle(DeleteCashFlowCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.CashFlows.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Raha voogu ei leitud.");
                return res;
            }

            _context.CashFlows.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}