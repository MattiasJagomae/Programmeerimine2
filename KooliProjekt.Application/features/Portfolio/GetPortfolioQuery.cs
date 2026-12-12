using KooliProjekt.Application.Dto;
using MediatR;

namespace KooliProjekt.Application.features.Portfolio
{
    public class GetPortfolioQuery : IRequest<PortfolioDto>
    {
        public int Id { get; set; }
    }
}