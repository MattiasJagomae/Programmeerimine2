using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class CreateMyPortfolioCommand : IRequest<OperationResult<int>>
    {
        public string Name { get; set; }
    }
}