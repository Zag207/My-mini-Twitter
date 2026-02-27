namespace Application.Common;

public record Error(string Code, string Message);

public record Result<T>(bool IsSuccess, T? Data, Error? Error)
{
    public static Result<T> Success(T data) => new(true, data, null);
    public static Result<T> Failure(Error error) => new(false, default, error);
    public static Result<T> Failure(string code, string message) => 
        Failure(new Error(code, message));
}