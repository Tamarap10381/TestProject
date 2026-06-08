namespace TestProject.Api.Contracts;

public sealed record UpdateTransactionApiRequest(
    decimal Amount,
    string Currency,
    string Description);
