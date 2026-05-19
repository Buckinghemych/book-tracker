using CleanArchitecture.Domain.Enums;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public record UpdateBookCommand(
    int Id,
    string Title,
    string? Author,
    int? PublishedYear,
    Genre Genre) : IRequest;