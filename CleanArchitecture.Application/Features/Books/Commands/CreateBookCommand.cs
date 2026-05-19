using CleanArchitecture.Domain.Enums;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public record CreateBookCommand(
    string Title,
    string? Author,
    int? PublishedYear,
    Genre Genre) : IRequest<int>;