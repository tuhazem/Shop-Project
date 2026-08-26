using System.Collections.Generic;

namespace ShopProject.Application.Common.Models
{
    public class Result
    {
        public bool IsSuccess { get; init; }
        public string? Message { get; init; }
        public List<string> Errors { get; init; } = new();
        public int StatusCode { get; init; } = 200;

        public static Result Success(string? message = null, int statusCode = 200) =>
            new() { IsSuccess = true, Message = message, StatusCode = statusCode };

        public static Result Failure(string error, int statusCode = 400) =>
            new() { IsSuccess = false, Errors = new List<string> { error }, Message = error, StatusCode = statusCode };

        public static Result Failure(IEnumerable<string> errors, string? message = "Validation failed", int statusCode = 400) =>
            new() { IsSuccess = false, Errors = new List<string>(errors), Message = message, StatusCode = statusCode };
    }

    public class Result<T> : Result
    {
        public T? Data { get; init; }

        public static Result<T> Success(T data, string? message = null, int statusCode = 200) =>
            new() { IsSuccess = true, Data = data, Message = message, StatusCode = statusCode };

        public static new Result<T> Failure(string error, int statusCode = 400) =>
            new() { IsSuccess = false, Data = default, Errors = new List<string> { error }, Message = error, StatusCode = statusCode };

        public static new Result<T> Failure(IEnumerable<string> errors, string? message = "Validation failed", int statusCode = 400) =>
            new() { IsSuccess = false, Data = default, Errors = new List<string>(errors), Message = message, StatusCode = statusCode };
    }
}
