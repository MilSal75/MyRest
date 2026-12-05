namespace MyRest.Application.Models.Results;

public sealed class OperationResult<T>
{
    public T? Value { get; }
    public OperationError? Error { get; }
    public string? Message { get; }
    public bool IsSuccessful => Error is null;

    private OperationResult(T? value, OperationError? error, string? message)
    {
        Value = value;
        Error = error;
        Message = message;
    }

    public static OperationResult<T> Success(T value) => new(value, null, null);

    public static OperationResult<T> Failure(OperationError error, string message)
        => new(default, error, message);
}