using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestProject.Api.Contracts;
using TestProject.Api.Security;
using TestProject.Application.Abstractions;
using TestProject.Application.Authentication;

namespace TestProject.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.LoginAsync(request, cancellationToken);

        return result.Succeeded ? Ok(result.Value) : Unauthorized(new { result.Error });
    }

    [Authorize]
    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(
        ChangePasswordApiRequest request,
        CancellationToken cancellationToken)
    {
        var result = await authService.ChangePasswordAsync(
            new ChangePasswordRequest(User.GetUserId(), request.CurrentPassword, request.NewPassword),
            cancellationToken);

        return result.Succeeded ? NoContent() : BadRequest(new { result.Error });
    }
}
