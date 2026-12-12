using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Portfolio
{
    public class DeletePortfolioCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeletePortfolioCommandHandler : IRequestHandler<DeletePortfolioCommand, OperationResult<Unit>>
    {
        private readonly IPortfolioRepository _portfolioRepository;

        public DeletePortfolioCommandHandler(IPortfolioRepository portfolioRepository)
        {
            _portfolioRepository = portfolioRepository;
        }

        public async Task<OperationResult<Unit>> Handle(DeletePortfolioCommand request, CancellationToken cancellationToken)
        {
            var entity = await _portfolioRepository.GetByIdAsync(request.Id, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Portfelli ei leitud.");
                return res;
            }

            await _portfolioRepository.DeleteAsync(entity, saveChanges: true, cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}