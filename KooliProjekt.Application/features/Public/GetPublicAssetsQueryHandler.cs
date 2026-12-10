using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public class GetPublicAssetsQueryHandler : IRequestHandler<GetPublicAssetsQuery, OperationResult<List<PublicAssetDto>>>
    {
        private readonly ApplicationDbContext _context;

        public GetPublicAssetsQueryHandler(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OperationResult<List<PublicAssetDto>>> Handle(GetPublicAssetsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<List<PublicAssetDto>>();

            result.Value = await _context.Assets
                .OrderBy(a => a.Id)
                .Select(a => new PublicAssetDto
                {
                    Id = a.Id,
                    Name = a.Name
                })
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}