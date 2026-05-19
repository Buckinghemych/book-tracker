using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public record FinishReadingCommand(
    int BookId,
    int Rating,
    string? Notes) : IRequest;