namespace CleanArchitecture.Domain.Exceptions;

public class BadRequestException(string message) : AppException(title: "Bad Request", message, statusCode: 400);