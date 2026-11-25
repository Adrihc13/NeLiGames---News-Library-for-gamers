using System.Diagnostics.CodeAnalysis;

namespace NeLiGames.Application.Common;

// Describes why an operation failed (an expected business error, not an exception).
public record Error(string Code, string Message);

// Outcome of an operation that returns no value.
public class Result
{
    protected Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    // Tells the compiler that Error is not null when IsSuccess is false,
    // so callers can use result.Error without the null-forgiving operator (!).
    [MemberNotNullWhen(false, nameof(Error))]
    public bool IsSuccess { get; }

    public Error? Error { get; }

    public static Result Success() => new(true, null);
    public static Result Failure(Error error) => new(false, error);
}

// Outcome of an operation that returns a value when it succeeds.
public class Result<T> : Result
{
    private Result(T value) : base(true, null) => Value = value;
    private Result(Error error) : base(false, error) { }

    public T? Value { get; }

    public static Result<T> Success(T value) => new(value);
    public static new Result<T> Failure(Error error) => new(error);
}
