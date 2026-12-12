using MediatR;
using System.Collections.Generic;
using KooliProjekt.Application.DTOs;

namespace KooliProjekt.Application.features.CashFlow
{
    public class GetCashFlowListQuery : IRequest<List<CashFlowDto>>
    {
    }
}