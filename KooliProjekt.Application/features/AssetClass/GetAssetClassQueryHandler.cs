using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.DTOs;
using MediatR;

namespace KooliProjekt.Application.features.AssetClass
{
    public class GetAssetClassQueryHandler : IRequestHandler<GetAssetClassQuery, AssetClassDto>
    {
        private readonly IAssetClassRepository _assetClassRepository;

        public GetAssetClassQueryHandler(IAssetClassRepository assetClassRepository)
        {
            _assetClassRepository = assetClassRepository;
        }

        public async Task<AssetClassDto> Handle(GetAssetClassQuery request, CancellationToken cancellationToken)
        {
            var entity = await _assetClassRepository.GetByIdAsync(request.Id, cancellationToken);

            if (entity == null)
            {
                return null;
            }

            return new AssetClassDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description
            };
        }
    }
}