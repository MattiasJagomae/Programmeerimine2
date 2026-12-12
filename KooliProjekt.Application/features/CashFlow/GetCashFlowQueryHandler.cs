using MediatR;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.features.CashFlow
{
    public class GetCashFlowQueryHandler : IRequestHandler<GetCashFlowQuery, CashFlowDto>
    {
        private readonly ICashFlowRepository _cashFlowRepository;

        public GetCashFlowQueryHandler(ICashFlowRepository cashFlowRepository)
        {
            _cashFlowRepository = cashFlowRepository;
        }

        public async Task<CashFlowDto> Handle(GetCashFlowQuery request, CancellationToken cancellationToken)
        {
            var entity = await _cashFlowRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                return null;
            }

            return new CashFlowDto
            {
                Id = entity.Id,
                PortfolioId = entity.PortfolioId,
                Date = entity.Date,
                Amount = entity.Amount,
                Type = entity.Type,
                Description = entity.Description
            };
        }
    }
}