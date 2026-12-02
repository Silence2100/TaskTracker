namespace TaskTracker.Application.Common.Exceptions;

public sealed class RequestValidationException : Exception
{
    public RequestValidationException(string message) : base(message) { }
}