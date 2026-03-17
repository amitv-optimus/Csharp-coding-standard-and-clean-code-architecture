namespace ECommerce.Application.Common.Models;

/// <summary>
/// A generic wrapper that represents either a successful result carrying a value,
/// or a failed result with a list of error messages.
/// </summary>
/// <typeparam name="T">The type of the value returned on success.</typeparam>
/// <remarks>
/// Use <see cref="Result{T}"/> as the return type of Application layer handlers
/// instead of throwing exceptions for expected validation failures.
/// This makes failure paths explicit and composable.
/// <para>Example:</para>
/// <code>
/// var result = await _mediator.Send(new CreateProductCommand(...));
/// if (!result.IsSuccess) return BadRequest(result.Errors);
/// </code>
/// </remarks>
public sealed class Result<T>
{
    /// <summary>Gets whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets the value returned by the operation. Only valid when <see cref="IsSuccess"/> is <c>true</c>.</summary>
    public T? Value { get; }

    /// <summary>Gets the list of error messages when the operation fails.</summary>
    public IReadOnlyList<string> Errors { get; }

    // Private constructors prevent direct instantiation; use the factory methods.
    private Result(T value)
    {
        IsSuccess = true;
        Value     = value;
        Errors    = [];
    }

    private Result(IEnumerable<string> errors)
    {
        IsSuccess = false;
        Errors    = errors.ToList().AsReadOnly();
    }

    /// <summary>
    /// Creates a successful result with the given value.
    /// </summary>
    /// <param name="value">The success value to wrap.</param>
    /// <returns>A successful <see cref="Result{T}"/>.</returns>
    public static Result<T> Success(T value) => new(value);

    /// <summary>
    /// Creates a failed result with the provided error messages.
    /// </summary>
    /// <param name="errors">One or more descriptive error messages.</param>
    /// <returns>A failed <see cref="Result{T}"/>.</returns>
    public static Result<T> Failure(params string[] errors) => new(errors);

    /// <summary>
    /// Creates a failed result from a collection of error messages.
    /// </summary>
    /// <param name="errors">The error messages.</param>
    /// <returns>A failed <see cref="Result{T}"/>.</returns>
    public static Result<T> Failure(IEnumerable<string> errors) => new(errors);
}

/// <summary>
/// A non-generic result type for operations that do not return a value (e.g., delete, update).
/// </summary>
public sealed class Result
{
    /// <summary>Gets whether the operation succeeded.</summary>
    public bool IsSuccess { get; }

    /// <summary>Gets the list of error messages. Empty on success.</summary>
    public IReadOnlyList<string> Errors { get; }

    private Result(bool isSuccess, IEnumerable<string> errors)
    {
        IsSuccess = isSuccess;
        Errors    = errors.ToList().AsReadOnly();
    }

    /// <summary>Returns a successful result with no value.</summary>
    public static Result Success() => new(true, []);

    /// <summary>Returns a failed result with the given error messages.</summary>
    public static Result Failure(params string[] errors) => new(false, errors);

    /// <summary>Returns a failed result from a collection of errors.</summary>
    public static Result Failure(IEnumerable<string> errors) => new(false, errors);
}
