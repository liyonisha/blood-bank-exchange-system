namespace BloodBank.Application.Common.Models;

public class Result<T>
{
    public bool Succeeded { get; init; }
    public T? Data { get; init; }
    public string? Message { get; init; }
    public IList<string> Errors { get; init; } = new List<string>();

    public static Result<T> Success(T data, string? message = null) =>
        new() { Succeeded = true, Data = data, Message = message };

    public static Result<T> Failure(string error) =>
        new() { Succeeded = false, Errors = new List<string> { error } };

    public static Result<T> Failure(IList<string> errors) =>
        new() { Succeeded = false, Errors = errors };
}

public class Result
{
    public bool Succeeded { get; init; }
    public string? Message { get; init; }
    public IList<string> Errors { get; init; } = new List<string>();

    public static Result Success(string? message = null) => new() { Succeeded = true, Message = message };
    public static Result Failure(string error) => new() { Succeeded = false, Errors = new List<string> { error } };
}
