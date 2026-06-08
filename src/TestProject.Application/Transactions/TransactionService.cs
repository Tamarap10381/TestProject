using TestProject.Application.Abstractions;
using TestProject.Application.Common;
using TestProject.Domain.Roles;
using TestProject.Domain.Transactions;

namespace TestProject.Application.Transactions;

public sealed class TransactionService(
    ITransactionRepository transactions,
    IUserRepository users) : ITransactionService
{
    public async Task<OperationResult<TransactionResponse>> CreateAsync(
        CreateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateTransaction(request.Amount, request.Currency, request.Description);

        if (validationError is not null)
        {
            return OperationResult<TransactionResponse>.Failure(validationError);
        }

        var requester = await users.GetByIdAsync(request.RequestedByUserId, cancellationToken);

        if (requester is null)
        {
            return OperationResult<TransactionResponse>.Failure("Requesting user was not found.");
        }

        if (!requester.HasRole(RoleNames.Operator))
        {
            return OperationResult<TransactionResponse>.Failure("Only operators can create transactions.");
        }

        var transaction = new Transaction
        {
            Amount = request.Amount,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            Description = request.Description.Trim(),
            RequestedByUserId = request.RequestedByUserId
        };

        transactions.Add(transaction);
        await transactions.SaveChangesAsync(cancellationToken);

        return OperationResult<TransactionResponse>.Success(ToResponse(transaction));
    }

    public async Task<OperationResult<TransactionResponse>> UpdateAsync(
        Guid transactionId,
        UpdateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateTransaction(request.Amount, request.Currency, request.Description);

        if (validationError is not null)
        {
            return OperationResult<TransactionResponse>.Failure(validationError);
        }

        var transaction = await transactions.GetByIdAsync(transactionId, cancellationToken);

        if (transaction is null)
        {
            return OperationResult<TransactionResponse>.Failure("Transaction was not found.");
        }

        if (transaction.Status is TransactionStatus.Authorized)
        {
            return OperationResult<TransactionResponse>.Failure("Authorized transactions cannot be updated.");
        }

        var updater = await users.GetByIdAsync(request.UpdatedByUserId, cancellationToken);

        if (updater is null)
        {
            return OperationResult<TransactionResponse>.Failure("Updating user was not found.");
        }

        if (!updater.HasRole(RoleNames.Operator))
        {
            return OperationResult<TransactionResponse>.Failure("Only operators can update transactions.");
        }

        transaction.Amount = request.Amount;
        transaction.Currency = request.Currency.Trim().ToUpperInvariant();
        transaction.Description = request.Description.Trim();
        transaction.UpdatedAt = DateTimeOffset.UtcNow;

        await transactions.SaveChangesAsync(cancellationToken);

        return OperationResult<TransactionResponse>.Success(ToResponse(transaction));
    }

    public async Task<OperationResult<TransactionResponse>> AuthorizeAsync(
        Guid transactionId,
        AuthorizeTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var transaction = await transactions.GetByIdAsync(transactionId, cancellationToken);

        if (transaction is null)
        {
            return OperationResult<TransactionResponse>.Failure("Transaction was not found.");
        }

        if (transaction.Status is TransactionStatus.Authorized)
        {
            return OperationResult<TransactionResponse>.Failure("Transaction is already authorized.");
        }

        var authorizer = await users.GetByIdAsync(request.AuthorizedByUserId, cancellationToken);

        if (authorizer is null)
        {
            return OperationResult<TransactionResponse>.Failure("Authorizing user was not found.");
        }

        if (!authorizer.HasRole(RoleNames.Controller))
        {
            return OperationResult<TransactionResponse>.Failure("Only controllers can authorize transactions.");
        }

        transaction.Status = TransactionStatus.Authorized;
        transaction.AuthorizedByUserId = request.AuthorizedByUserId;
        transaction.AuthorizedAt = DateTimeOffset.UtcNow;

        await transactions.SaveChangesAsync(cancellationToken);

        return OperationResult<TransactionResponse>.Success(ToResponse(transaction));
    }

    private static TransactionResponse ToResponse(Transaction transaction)
    {
        return new TransactionResponse(
            transaction.Id,
            transaction.Amount,
            transaction.Currency,
            transaction.Description,
            transaction.Status,
            transaction.RequestedByUserId,
            transaction.AuthorizedByUserId,
            transaction.CreatedAt,
            transaction.UpdatedAt,
            transaction.AuthorizedAt);
    }

    private static string? ValidateTransaction(decimal amount, string currency, string description)
    {
        if (amount <= 0)
        {
            return "Transaction amount must be greater than zero.";
        }

        if (string.IsNullOrWhiteSpace(currency) || currency.Trim().Length != 3)
        {
            return "Currency must be a three-letter code.";
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            return "Description is required.";
        }

        return null;
    }
}
