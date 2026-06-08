using TestProject.Domain.Users;

namespace TestProject.Domain.Transactions;

public sealed class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public decimal Amount { get; set; }

    public required string Currency { get; set; }

    public required string Description { get; set; }

    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;

    public Guid RequestedByUserId { get; set; }

    public User? RequestedByUser { get; set; }

    public Guid? AuthorizedByUserId { get; set; }

    public User? AuthorizedByUser { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset? UpdatedAt { get; set; }

    public DateTimeOffset? AuthorizedAt { get; set; }
}
