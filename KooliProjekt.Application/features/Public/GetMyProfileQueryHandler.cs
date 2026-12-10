using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace KooliProjekt.Application.Features.Public
{
    public class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, OperationResult<MyProfileDto>>
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GetMyProfileQueryHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Task<OperationResult<MyProfileDto>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<MyProfileDto>();
            var user = _httpContextAccessor.HttpContext?.User;

            var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId))
            {
                result.AddError("Kasutaja ei ole tuvastatud.");
                return Task.FromResult(result);
            }

            result.Value = new MyProfileDto
            {
                UserId = userId,
                Email = user.FindFirstValue(ClaimTypes.Email) ?? user.FindFirstValue("email"),
                Name = user.Identity?.Name ?? user.FindFirstValue("name")
            };

            return Task.FromResult(result);
        }
    }
}