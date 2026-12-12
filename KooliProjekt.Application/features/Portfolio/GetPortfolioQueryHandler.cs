using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using MediatR;

namespace KooliProjekt.Application.features.Portfolio
{
    public class GetPortfolioQueryHandler : IRequestHandler<GetPortfolioQuery, PortfolioDto>
    {
        private readonly IPortfolioRepository _portfolioRepository;

        public GetPortfolioQueryHandler(IPortfolioRepository portfolioRepository)
        {
            _portfolioRepository = portfolioRepository;
        }

        public async Task<PortfolioDto> Handle(GetPortfolioQuery request, CancellationToken cancellationToken)
        {
            var entity = await _portfolioRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                return null;
            }

            return new PortfolioDto
            {
                Id = entity.Id,
                Name = entity.Name,
                StartDate = entity.StartDate,
                InitialValue = entity.InitialValue,
                CurrentValue = entity.CurrentValue,
                UserId = entity.UserId
            };
        }
    }
}