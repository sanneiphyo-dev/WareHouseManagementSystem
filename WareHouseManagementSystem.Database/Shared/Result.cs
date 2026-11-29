namespace WareHouseManagementSystem.Database.Shared;

public enum EnumResultType
{
    None = 0,
    Success = 1,
    ValidationError = 2,
    NotFound = 3,
    Conflict = 4,
    Unauthorized = 5,
    Forbidden = 6,
    SystemError = 7
}

public class Result<T>
{
    public bool IsSuccess { get; init; }
    public bool IsError => !IsSuccess;
    public EnumResultType Type { get; init; }
    public string Message { get; init; } = string.Empty;
    public T? Data { get; init; }

    public static Result<T> Success(T data, string message = "Success") =>
        new()
        {
            IsSuccess = true,
            Type = EnumResultType.Success,
            Message = message,
            Data = data
        };

    public static Result<T> ValidationError(string message) =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.ValidationError,
            Message = message
        };

    public static Result<T> NotFound(string message) =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.NotFound,
            Message = message
        };

    public static Result<T> Conflict(string message) =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.Conflict,
            Message = message
        };

    public static Result<T> Unauthorized(string message = "Unauthorized") =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.Unauthorized,
            Message = message
        };

    public static Result<T> Forbidden(string message = "Forbidden") =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.Forbidden,
            Message = message
        };

    public static Result<T> SystemError(string message = "An unexpected error occurred.") =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.SystemError,
            Message = message
        };
}

public class Result : Result<object?>
{
    public static Result Success(string message = "Success") =>
        new()
        {
            IsSuccess = true,
            Type = EnumResultType.Success,
            Message = message
        };

    public new static Result ValidationError(string message) =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.ValidationError,
            Message = message
        };

    public new static Result NotFound(string message) =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.NotFound,
            Message = message
        };

    public new static Result Conflict(string message) =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.Conflict,
            Message = message
        };

    public new static Result Unauthorized(string message = "Unauthorized") =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.Unauthorized,
            Message = message
        };

    public new static Result Forbidden(string message = "Forbidden") =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.Forbidden,
            Message = message
        };

    public new static Result SystemError(string message = "An unexpected error occurred.") =>
        new()
        {
            IsSuccess = false,
            Type = EnumResultType.SystemError,
            Message = message
        };
}
