using CleanArchitecture.Application.Common.Models;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public record GetBooksByAuthorQuery(string Author) : IRequest<IReadOnlyList<BookDto>>;