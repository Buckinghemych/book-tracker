using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public record StartReadingCommand(int BookId) : IRequest;