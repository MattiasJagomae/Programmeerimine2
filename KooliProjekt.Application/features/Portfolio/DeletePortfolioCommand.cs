using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Portfolio
{
    public class DeletePortfolioCommand : IRequest<OperationResult<Unit>>
    {
        public int Id { get; set; }
    }

    public class DeletePortfolioCommandHandler : IRequestHandler<DeletePortfolioCommand, OperationResult<Unit>>
    {
        private readonly ApplicationDbContext _context;

        public DeletePortfolioCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<Unit>> Handle(DeletePortfolioCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Portfolios.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult<Unit>();
                res.AddError("Portfelli ei leitud.");
                return res;
            }

            _context.Portfolios.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<Unit>();
            result.Value = Unit.Value;
            return result;
        }
    }
}
