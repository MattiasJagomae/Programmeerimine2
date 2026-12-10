using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, OperationResult<string>>
    {
        public Task<OperationResult<string>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<string>();

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                result.AddError("E-post on kohustuslik.");
                return Task.FromResult(result);
            }

            if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
            {
                result.AddError("Parool peab olema vähemalt 6 märki pikk.");
                return Task.FromResult(result);
            }

            // Kui kasutad ASP.NET Identity UserManager<T> või oma Users tabelit, loo kasutaja siin.
            result.Value = request.Email.Trim();
            return Task.FromResult(result);
        }
    }
}