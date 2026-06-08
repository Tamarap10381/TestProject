using System.Security.Claims;

namespace TestProject.Api.Security;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var parsedUserId))
        {
            throw new InvalidOperationException("Authenticated user ID claim is missing or invalid.");
        }

        return parsedUserId;
    }
}
