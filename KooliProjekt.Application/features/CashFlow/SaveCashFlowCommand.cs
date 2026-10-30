using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.CashFlow
{
    public class SaveCashFlowCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public int PortfolioId { get; set; }
    }

    public class SaveCashFlowCommandHandler : IRequestHandler<SaveCashFlowCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SaveCashFlowCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SaveCashFlowCommand request, CancellationToken cancellationToken)
        {
            Data.CashFlow entity;

            if (request.Id == 0)
            {
                entity = new Data.CashFlow();
                _context.CashFlows.Add(entity);
            }
            else
            {
                entity = await _context.CashFlows.FindAsync(new object[] { request.Id }, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Raha voogu ei leitud.");
                    return res;
                }
            }

            entity.Amount = request.Amount;
            entity.PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : 1;

            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}