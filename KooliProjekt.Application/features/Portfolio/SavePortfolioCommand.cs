using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Portfolio
{
    public class SavePortfolioCommand : IRequest<OperationResult<int>>
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class SavePortfolioCommandHandler : IRequestHandler<SavePortfolioCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;

        public SavePortfolioCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<int>> Handle(SavePortfolioCommand request, CancellationToken cancellationToken)
        {
            Data.Portfolio entity;

            if (request.Id == 0)
            {
                entity = new Data.Portfolio();
                _context.Portfolios.Add(entity);
            }
            else
            {
                entity = await _context.Portfolios.FindAsync(new object[] { request.Id }, cancellationToken);
                if (entity == null)
                {
                    var res = new OperationResult<int>();
                    res.AddError("Portfelli ei leitud.");
                    return res;
                }
            }

            entity.Name = request.Name;

            await _context.SaveChangesAsync(cancellationToken);

            var result = new OperationResult<int>();
            result.Value = entity.Id;
            return result;
        }
    }
}