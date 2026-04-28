using System.Collections.Generic;

namespace BIS_ERP.Shared.Application.Models;

public class Result
{
    public bool Succeeded { get; protected set; }
    public string Message { get; protected set; } = string.Empty;
    public List<string> Errors { get; protected set; } = new();

    public static Result Success(string message = "") => new() { Succeeded = true, Message = message };
    public static Result Failure(IEnumerable<string> errors, string message = "") => new() { Succeeded = false, Errors = new(errors), Message = message };
    public static Result Failure(string error) => new() { Succeeded = false, Errors = new() { error } };
}

public class Result<T> : Result
{
    public T? Data { get; private set; }

    public static Result<T> Success(T data, string message = "") => new() { Succeeded = true, Data = data, Message = message };
    public new static Result<T> Failure(IEnumerable<string> errors, string message = "") => new() { Succeeded = false, Errors = new(errors), Message = message };
    public new static Result<T> Failure(string error) => new() { Succeeded = false, Errors = new() { error } };
}
