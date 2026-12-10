using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyProfileDto
    {
        public string UserId { get; set; }
        public string Email { get; set; }
        public string Name { get; set; }
    }

    public class GetMyProfileQuery : IRequest<OperationResult<MyProfileDto>>
    {
    }
}