using MediatR;
using System.Collections.Generic;
using KooliProjekt.Application.Dto;

namespace KooliProjekt.Application.features.Portfolio
{
    public class GetPortfolioListQuery : IRequest<List<PortfolioDto>>
    {
    }
}