using System.Collections.ObjectModel;

namespace CleanArchitecture.Domain.Exceptions;

public class ValidationException(IDictionary<string, string[]> errors) : AppException(title: "Validation Failed",
    message: "One or more validation errors occurred.",
    statusCode: 422)
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = new ReadOnlyDictionary<string, string[]>(errors);

    public ValidationException(string field, string error)
        : this(new Dictionary<string, string[]> { { field, [error] } })
    { }
}