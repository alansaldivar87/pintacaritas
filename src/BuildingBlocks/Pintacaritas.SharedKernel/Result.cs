namespace Pintacaritas.SharedKernel;

public readonly struct Result : IEquatable<Result>
{
    public bool IsSuccess { get; }
    public Error Error { get; }
    public bool IsFailure => !IsSuccess;

    private Result(bool success, Error error)
    {
        if (success && error != Error.None)
        {
            throw new InvalidOperationException("Successful result cannot carry an error.");
        }
        if (!success && error == Error.None)
        {
            throw new InvalidOperationException("Failed result must carry an error.");
        }
        IsSuccess = success;
        Error = error;
    }

    public static Result Ok() => new(true, Error.None);
    public static Result Fail(Error error) => new(false, error);

    public static Result<T> Ok<T>(T value) => Result<T>.Ok(value);
    public static Result<T> Fail<T>(Error error) => Result<T>.Fail(error);

    public bool Equals(Result other) => IsSuccess == other.IsSuccess && Error == other.Error;
    public override bool Equals(object? obj) => obj is Result r && Equals(r);
    public override int GetHashCode() => HashCode.Combine(IsSuccess, Error);
    public static bool operator ==(Result left, Result right) => left.Equals(right);
    public static bool operator !=(Result left, Result right) => !left.Equals(right);
}

public readonly struct Result<T> : IEquatable<Result<T>>
{
    private readonly T? _value;

    public bool IsSuccess { get; }
    public Error Error { get; }
    public bool IsFailure => !IsSuccess;

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Cannot access value of a failed result.");

    private Result(bool success, T? value, Error error)
    {
        IsSuccess = success;
        _value = value;
        Error = error;
    }

    public static Result<T> Ok(T value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Result<T>(true, value, Error.None);
    }

    public static Result<T> Fail(Error error)
    {
        if (error == Error.None)
        {
            throw new InvalidOperationException("Failed result must carry an error.");
        }
        return new Result<T>(false, default, error);
    }

    public Result<TOut> Map<TOut>(Func<T, TOut> mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        return IsSuccess ? Result<TOut>.Ok(mapper(Value)) : Result<TOut>.Fail(Error);
    }

    public Result<TOut> Bind<TOut>(Func<T, Result<TOut>> binder)
    {
        ArgumentNullException.ThrowIfNull(binder);
        return IsSuccess ? binder(Value) : Result<TOut>.Fail(Error);
    }

    public bool Equals(Result<T> other) =>
        IsSuccess == other.IsSuccess
        && Error == other.Error
        && EqualityComparer<T?>.Default.Equals(_value, other._value);

    public override bool Equals(object? obj) => obj is Result<T> r && Equals(r);
    public override int GetHashCode() => HashCode.Combine(IsSuccess, Error, _value);
    public static bool operator ==(Result<T> left, Result<T> right) => left.Equals(right);
    public static bool operator !=(Result<T> left, Result<T> right) => !left.Equals(right);
}
