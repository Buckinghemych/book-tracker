using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public record DeleteBookCommand(int Id) : IRequest;