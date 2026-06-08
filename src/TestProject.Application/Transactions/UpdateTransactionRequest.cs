namespace TestProject.Application.Transactions;

public sealed record UpdateTransactionRequest(
    decimal Amount,
    string Currency,
    string Description,
    Guid UpdatedByUserId);
