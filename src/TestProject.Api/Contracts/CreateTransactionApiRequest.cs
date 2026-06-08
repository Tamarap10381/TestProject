namespace TestProject.Api.Contracts;

public sealed record CreateTransactionApiRequest(
    decimal Amount,
    string Currency,
    string Description);
