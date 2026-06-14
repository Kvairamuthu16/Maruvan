using System;
using System.Collections.Generic;

namespace Maruvan.SharedKernel.Domain
{
    public sealed class Result<T>
    {
        public bool IsSuccess { get; }
        public T? Value { get; }
        public string? Error { get; }
        public List<string> Errors { get; } = [];

        private Result(T value) { IsSuccess = true; Value = value; }
        private Result(string error) { IsSuccess = false; Error = error; }
        private Result(List<string> errors) { IsSuccess = false; Errors = errors; }

        public static Result<T> Success(T value) => new(value);
        public static Result<T> Failure(string error) => new(error);
        public static Result<T> Failure(List<string> errors) => new(errors);

        public Result<TOut> Map<TOut>(Func<T, TOut> mapper) =>
            IsSuccess ? Result<TOut>.Success(mapper(Value!)) : Result<TOut>.Failure(Error!);
    }

    public sealed class Result
    {
        public bool IsSuccess { get; }
        public string? Error { get; }

        private Result(bool success, string? error = null) { IsSuccess = success; Error = error; }

        public static Result Success() => new(true);
        public static Result Failure(string error) => new(false, error);
    }
}
