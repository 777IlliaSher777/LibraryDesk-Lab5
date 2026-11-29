namespace LibraryDesk.Core.Errors;
 
/// <summary>
/// Результат операції: або значення, або пояснення помилки.
/// </summary>
/// <typeparam name="T">Тип значення.</typeparam>
public readonly struct Result<T>
{
    private Result(bool isSuccess, T? value, string error)
    {
        IsSuccess = isSuccess;
        Value = value;
        Error = error;
    }
 
    public bool IsSuccess { get; }
 
    public T? Value { get; }
 
    public string Error { get; }
 
    public static Result<T> Ok(T value)
    {
        return new Result<T>(true, value, string.Empty);
    }
 
    public static Result<T> Fail(string error)
    {
        return new Result<T>(false, default, error);
    }
}
