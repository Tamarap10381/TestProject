using TestProject.Application.Abstractions;
using TestProject.Application.Common;

namespace TestProject.Application.Authentication;

public sealed class AuthService(
    IUserRepository users,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IAuthService
{
    public async Task<OperationResult<LoginResponse>> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await users.GetByUserNameAsync(request.UserName, cancellationToken);        

        var response = new LoginResponse(
            user.Id,
            user.UserName,
            user.Roles.Select(role => role.Name).Order().ToArray(),
            jwtTokenGenerator.CreateToken(user));

        return OperationResult<LoginResponse>.Success(response);
    }

    public async Task<OperationResult<bool>> ChangePasswordAsync(
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var user = await users.GetByIdAsync(request.UserId, cancellationToken);

        if (user is null)
        {
            return OperationResult<bool>.Failure("User was not found.");
        }

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
        {
            return OperationResult<bool>.Failure("Current password is incorrect.");
        }

        user.PasswordHash = passwordHasher.Hash(request.NewPassword);
        await users.SaveChangesAsync(cancellationToken);

        return OperationResult<bool>.Success(true);
    }
}
