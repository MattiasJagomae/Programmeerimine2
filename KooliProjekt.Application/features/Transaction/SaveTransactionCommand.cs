using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Transaction
{
    public class SaveTransactionCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Type { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public decimal Fees { get; set; }
        public int AssetId { get; set; }
        public int PortfolioId { get; set; }
    }

    public class SaveTransactionCommandHandler : IRequestHandler<SaveTransactionCommand, OperationResult<int>>
    {
        private readonly ITransactionRepository _transactionRepository;

        public SaveTransactionCommandHandler(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<OperationResult<int>> Handle(SaveTransactionCommand request, CancellationToken cancellationToken)
        {
            Data.Transaction entity;

            if (request.Id == 0)
            {
                entity = new Data.Transaction
                {
                    Date = request.Date,
                    Type = request.Type ?? string.Empty,
                    Quantity = request.Quantity,
                    UnitPrice = request.UnitPrice,
                    Total = request.Total != 0 ? request.Total : request.Quantity * request.UnitPrice,
                    Fees = request.Fees,
                    AssetId = request.AssetId > 0 ? request.AssetId : 1,
                    PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : 1
                };

                await _transactionRepository.AddAsync(entity, saveChanges: true, cancellationToken);
            }
            else
            {
                entity = await _transactionRepository.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Tehingut ei leitud.");
                    return res;
                }

                entity.Date = request.Date;
                if (!string.IsNullOrEmpty(request.Type))
                {
                    entity.Type = request.Type;
                }
                entity.Quantity = request.Quantity;
                entity.UnitPrice = request.UnitPrice;
                entity.Total = request.Total != 0 ? request.Total : request.Quantity * request.UnitPrice;
                entity.Fees = request.Fees;
                entity.AssetId = request.AssetId > 0 ? request.AssetId : entity.AssetId;
                entity.PortfolioId = request.PortfolioId > 0 ? request.PortfolioId : entity.PortfolioId;

                await _transactionRepository.UpdateAsync(entity, saveChanges: true, cancellationToken);
            }

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}