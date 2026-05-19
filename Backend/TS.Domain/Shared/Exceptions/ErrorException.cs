namespace TS.Domain.Shared.Exceptions;

public class ErrorException : Exception
{
    public string Code { get; }
    public string? Field { get; }

    public ErrorException(string code, string? field = null, string? message = null, Exception? innerException = null
    ) : base(message, innerException)
    {
        Code = code;
        Field = field;
    } 
}