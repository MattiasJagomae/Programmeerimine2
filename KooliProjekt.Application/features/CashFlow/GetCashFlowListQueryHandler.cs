using MediatR;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.features.CashFlow
{
    public class GetCashFlowListQueryHandler : IRequestHandler<GetCashFlowListQuery, List<CashFlowDto>>
    {
        private readonly ICashFlowRepository _cashFlowRepository;

        public GetCashFlowListQueryHandler(ICashFlowRepository cashFlowRepository)
        {
            _cashFlowRepository = cashFlowRepository;
        }

        public async Task<List<CashFlowDto>> Handle(GetCashFlowListQuery request, CancellationToken cancellationToken)
        {
            var items = await _cashFlowRepository.GetAllAsync(cancellationToken);

            return items.Select(entity => new CashFlowDto
            {
                Id = entity.Id,
                PortfolioId = entity.PortfolioId,
                Date = entity.Date,
                Amount = entity.Amount,
                Type = entity.Type,
                Description = entity.Description
            }).ToList();
        }
    }
}