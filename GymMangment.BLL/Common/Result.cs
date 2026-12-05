namespace GymMangment.BLL.Common
{
    public sealed record Result(bool success, string? error = null, resultkind kind = resultkind.Ok)
    {
        public static Result Ok() => new(true);
        public static Result Fail(string error, resultkind kind = resultkind.Conflict) => new(false, error, kind);
        public static Result NotFound(string error = "NotFound") => new(false, error, resultkind.NotFound);
        public static Result ValidationError(string error) => new(false, error, resultkind.ValidationError);
    }

    public sealed record Result<T>(bool success, T? value = default, string? error = null, resultkind kind = resultkind.Ok)
    {
        public static Result<T> Ok(T value) => new(true, value);
        public static Result<T> Fail(string error, resultkind kind = resultkind.Conflict) => new(false, default, error, kind);
        public static Result<T> ValidationError(string error) => new(false, default, error, resultkind.ValidationError);
    }

    public enum resultkind
    {
        Ok,
        NotFound,
        Conflict,
        ValidationError,
        Forbidden,
    }
}
