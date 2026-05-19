namespace CleanArchitecture.Domain.Exceptions;

public class NotFoundException : AppException
{
    public NotFoundException(string resource, object key)
        : base(
            title: "Not Found",
            message: $"{resource} with key '{key}' was not found.",
            statusCode: 404)
    { }

    public NotFoundException(string message)
        : base(title: "Not Found", message, statusCode: 404)
    { }
}