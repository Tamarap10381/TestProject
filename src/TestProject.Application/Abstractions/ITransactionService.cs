using TestProject.Application.Common;
using TestProject.Application.Transactions;

namespace TestProject.Application.Abstractions;

public interface ITransactionService
{
    Task<OperationResult<TransactionResponse>> CreateAsync(CreateTransactionRequest request, CancellationToken cancellationToken);

    Task<OperationResult<TransactionResponse>> UpdateAsync(Guid transactionId, UpdateTransactionRequest request, CancellationToken cancellationToken);

    Task<OperationResult<TransactionResponse>> AuthorizeAsync(Guid transactionId, AuthorizeTransactionRequest request, CancellationToken cancellationToken);
}
