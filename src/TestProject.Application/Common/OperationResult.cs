namespace TestProject.Application.Common;

public sealed record OperationResult<T>(bool Succeeded, T? Value, string? Error)
{
    public static OperationResult<T> Success(T value)
    {
        return new OperationResult<T>(true, value, null);
    }

    public static OperationResult<T> Failure(string error)
    {
        return new OperationResult<T>(false, default, error);
    }
}
