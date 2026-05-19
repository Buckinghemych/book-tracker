namespace CleanArchitecture.Domain.Exceptions;

public abstract class AppException(string title, string message, int statusCode) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}