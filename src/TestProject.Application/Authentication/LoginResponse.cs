using TestProject.Application.Abstractions;

namespace TestProject.Application.Authentication;

public sealed record LoginResponse(
    Guid UserId,
    string UserName,
    IReadOnlyCollection<string> Roles,
    JwtToken Token);
