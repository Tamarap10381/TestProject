namespace TestProject.Application.Abstractions;

public sealed record JwtToken(string Value, DateTimeOffset ExpiresAt);
