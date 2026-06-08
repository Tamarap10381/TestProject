using TestProject.Domain.Transactions;

namespace TestProject.Application.Transactions;

public sealed record TransactionResponse(
    Guid Id,
    decimal Amount,
    string Currency,
    string Description,
    TransactionStatus Status,
    Guid RequestedByUserId,
    Guid? AuthorizedByUserId,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    DateTimeOffset? AuthorizedAt);
