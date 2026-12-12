using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Portfolio
{
    public class SavePortfolioCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public decimal InitialValue { get; set; }
        public decimal CurrentValue { get; set; }
        public string UserId { get; set; } = string.Empty;
    }

    public class SavePortfolioCommandHandler : IRequestHandler<SavePortfolioCommand, OperationResult<int>>
    {
        private readonly IPortfolioRepository _portfolioRepository;

        public SavePortfolioCommandHandler(IPortfolioRepository portfolioRepository)
        {
            _portfolioRepository = portfolioRepository;
        }

        public async Task<OperationResult<int>> Handle(SavePortfolioCommand request, CancellationToken cancellationToken)
        {
            Data.Portfolio entity;

            if (request.Id == 0)
            {
                entity = new Data.Portfolio
                {
                    Name = request.Name ?? string.Empty,
                    StartDate = request.StartDate == default ? DateTime.UtcNow : request.StartDate,
                    InitialValue = request.InitialValue,
                    CurrentValue = request.CurrentValue != 0 ? request.CurrentValue : request.InitialValue,
                    UserId = request.UserId ?? string.Empty
                };

                await _portfolioRepository.AddAsync(entity, saveChanges: true, cancellationToken);
            }
            else
            {
                entity = await _portfolioRepository.GetByIdAsync(request.Id, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Portfelli ei leitud.");
                    return res;
                }

                entity.Name = request.Name ?? entity.Name;
                if (request.StartDate != default)
                {
                    entity.StartDate = request.StartDate;
                }
                entity.InitialValue = request.InitialValue;
                entity.CurrentValue = request.CurrentValue;
                if (!string.IsNullOrEmpty(request.UserId))
                {
                    entity.UserId = request.UserId;
                }

                await _portfolioRepository.UpdateAsync(entity, saveChanges: true, cancellationToken);
            }

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}