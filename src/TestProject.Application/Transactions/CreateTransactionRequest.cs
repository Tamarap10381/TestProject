namespace TestProject.Application.Transactions;

public sealed record CreateTransactionRequest(
    decimal Amount,
    string Currency,
    string Description,
    Guid RequestedByUserId);
