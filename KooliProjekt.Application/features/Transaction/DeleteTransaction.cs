using MediatR;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;

namespace KooliProjekt.Application.features.Transaction
{
    public class DeleteTransactionCommand : IRequest<OperationResult>
    {
        public int Id { get; set; }
    }

    public class DeleteTransactionCommandHandler : IRequestHandler<DeleteTransactionCommand, OperationResult>
    {
        private readonly ApplicationDbContext _context;

        public DeleteTransactionCommandHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
        {
            var entity = await _context.Transactions.FindAsync(new object[] { request.Id }, cancellationToken);
            if (entity == null)
            {
                var res = new OperationResult();
                res.AddError("Tehingut ei leitud.");
                return res;
            }

            _context.Transactions.Remove(entity);
            await _context.SaveChangesAsync(cancellationToken);

            return new OperationResult();
        }
    }
}
