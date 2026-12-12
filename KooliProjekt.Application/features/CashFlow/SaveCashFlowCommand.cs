using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.CashFlow
{
    public class SaveCashFlowCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public int PortfolioId { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class SaveCashFlowCommandHandler : IRequestHandler<SaveCashFlowCommand, OperationResult<int>>
    {
        private readonly ICashFlowRepository _cashFlowRepository;

        public SaveCashFlowCommandHandler(ICashFlowRepository cashFlowRepository)
        {
            _cashFlowRepository = cashFlowRepository;
        }

        public async Task<OperationResult<int>> Handle(SaveCashFlowCommand request, CancellationToken cancellationToken)
        {
            Data.CashFlow entity;

            if (request.Id == 0)
            {
                entity = new Data.CashFlow
                {
                    PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : 1,
                    Date = request.Date == default ? DateTime.UtcNow : request.Date,
                    Amount = request.Amount,
                    Type = request.Type ?? string.Empty,
                    Description = request.Description ?? string.Empty
                };

                await _cashFlowRepository.AddAsync(entity, saveChanges: true, cancellationToken);
            }
            else
            {
                entity = await _cashFlowRepository.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Raha voogu ei leitud.");
                    return res;
                }

                entity.PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : entity.PortfolioId;
                entity.Date = request.Date == default ? entity.Date : request.Date;
                entity.Amount = request.Amount;
                entity.Type = request.Type ?? entity.Type;
                entity.Description = request.Description ?? entity.Description;

                await _cashFlowRepository.UpdateAsync(entity, saveChanges: true, cancellationToken);
            }

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}