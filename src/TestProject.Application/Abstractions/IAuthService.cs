using TestProject.Application.Authentication;
using TestProject.Application.Common;

namespace TestProject.Application.Abstractions;

public interface IAuthService
{
    Task<OperationResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task<OperationResult<bool>> ChangePasswordAsync(ChangePasswordRequest request, CancellationToken cancellationToken);
}
