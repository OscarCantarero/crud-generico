namespace EjercicioAcademiaCRUDGenerico.Shared.Results;

public class Result
{
    public bool IsSuccess { get; protected set; }
    public string? ErrorCode { get; protected set; }
    public string? ErrorMessage { get; protected set; }

    public static Result Success() => new Result { IsSuccess = true };

    public static Result Failure(string errorCode, string errorMessage) => new Result
    {
        IsSuccess = false,
        ErrorCode = errorCode,
        ErrorMessage = errorMessage
    };
}

public class Result<T> : Result
{
    public T? Value { get; private set; }

    public static Result<T> Success(T value) => new Result<T>
    {
        IsSuccess = true,
        Value = value
    };

    public static new Result<T> Failure(string errorCode, string errorMessage) => new Result<T>
    {
        IsSuccess = false,
        ErrorCode = errorCode,
        ErrorMessage = errorMessage
    };
}
