using MediatR;
using KooliProjekt.Application.DTOs;

namespace KooliProjekt.Application.features.CashFlow
{
    public class GetCashFlowQuery : IRequest<CashFlowDto>
    {
        public int Id { get; set; }
    }
}