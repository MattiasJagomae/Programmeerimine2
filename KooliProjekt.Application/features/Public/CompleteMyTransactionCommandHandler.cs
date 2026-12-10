using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class CompleteMyTransactionCommandHandler : IRequestHandler<CompleteMyTransactionCommand, OperationResult<int>>
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CompleteMyTransactionCommandHandler(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<OperationResult<int>> Handle(CompleteMyTransactionCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<int>();

            var userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                result.AddError("Kasutaja ei ole tuvastatud.");
                return result;
            }

            var transaction = await _context.Transactions
                .Include(t => t.Portfolio)
                .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

            if (transaction == null)
            {
                result.AddError("Tehingut ei leitud.");
                return result;
            }

            // Kontrolli omandiõigust (kas portfelli UserId või tehingu UserId klapib)
            var ownerId = transaction.Portfolio?.UserId.ToString();
            if (string.IsNullOrWhiteSpace(ownerId) || ownerId != userId)
            {
                result.AddError("Sul ei ole õigust seda tehingut lõpetada.");
                return result;
            }

            // Kui Transaction-il on olek/staatus (nt IsCompleted või Status), uuenda siin.
            await _context.SaveChangesAsync(cancellationToken);

            result.Value = transaction.Id;
            return result;
        }
    }
}