using MediatR;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.features.Portfolio
{
    public class GetPortfolioListQueryHandler : IRequestHandler<GetPortfolioListQuery, List<PortfolioDto>>
    {
        private readonly IPortfolioRepository _portfolioRepository;

        public GetPortfolioListQueryHandler(IPortfolioRepository portfolioRepository)
        {
            _portfolioRepository = portfolioRepository;
        }

        public async Task<List<PortfolioDto>> Handle(GetPortfolioListQuery request, CancellationToken cancellationToken)
        {
            var items = await _portfolioRepository.GetAllAsync(cancellationToken);

            return items.Select(entity => new PortfolioDto
            {
                Id = entity.Id,
                Name = entity.Name,
                StartDate = entity.StartDate,
                InitialValue = entity.InitialValue,
                CurrentValue = entity.CurrentValue,
                UserId = entity.UserId
            }).ToList();
        }
    }
}