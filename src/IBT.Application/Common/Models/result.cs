namespace IBT.Application.Common.Models
{
    public class Result<T>
    {
        public bool Success { get; init; }
        public T? Data { get; init; }
        public string? Message { get; init; }
        public IDictionary<string, string[]>? Errors { get; init; }

        public static Result<T> Ok(T data, string? message = null) => new()
        {
            Success = true,
            Data = data,
            Message = message
        };

        public static Result<T> Fail(string message) => new()
        {
            Success = false,
            Message = message
        };

        public static Result<T> Fail(IDictionary<string, string[]> errors, string? message = null) => new()
        {
            Success = false,
            Errors = errors,
        };
    }

    public class Result
    {
        public bool Success { get; init; }
        public string? Message { get; init; }

        public static Result Ok(string? message = null) => new()
        {
            Success = true,
            Message = message
        };

        public static Result Fail(string message) => new()
        {
            Success = false,
            Message = message
        };
    }
}