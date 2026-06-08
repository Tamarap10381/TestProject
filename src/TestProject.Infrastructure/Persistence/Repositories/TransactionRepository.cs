using Microsoft.EntityFrameworkCore;
using TestProject.Application.Abstractions;
using TestProject.Domain.Transactions;

namespace TestProject.Infrastructure.Persistence.Repositories;

public sealed class TransactionRepository(AppDbContext dbContext) : ITransactionRepository
{
    public Task<Transaction?> GetByIdAsync(Guid transactionId, CancellationToken cancellationToken)
    {
        return dbContext.Transactions
            .SingleOrDefaultAsync(transaction => transaction.Id == transactionId, cancellationToken);
    }

    public void Add(Transaction transaction)
    {
        dbContext.Transactions.Add(transaction);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
