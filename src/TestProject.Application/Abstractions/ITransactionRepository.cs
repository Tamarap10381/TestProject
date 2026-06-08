using TestProject.Domain.Transactions;

namespace TestProject.Application.Abstractions;

public interface ITransactionRepository
{
    Task<Transaction?> GetByIdAsync(Guid transactionId, CancellationToken cancellationToken);

    void Add(Transaction transaction);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
