namespace InventoryManager.CrossCutting.Abstractions;

public enum ResultErrorType
{
    None,
    NotFound,
    Validation,
    Failure,
}

public sealed class Result<T>
{
    private Result(bool isSuccess, T? value, string? errorMessage, ResultErrorType errorType)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorMessage = errorMessage;
        ErrorType = errorType;
    }

    public bool IsSuccess { get; }
    public T? Value { get; }
    public string? ErrorMessage { get; }
    public ResultErrorType ErrorType { get; }

    public static Result<T> Success(T value) => new(true, value, null, ResultErrorType.None);
    public static Result<T> NotFound(string message) => new(false, default, message, ResultErrorType.NotFound);
    public static Result<T> Failure(string message) => new(false, default, message, ResultErrorType.Failure);
    public static Result<T> ValidationError(string message) => new(false, default, message, ResultErrorType.Validation);
}
