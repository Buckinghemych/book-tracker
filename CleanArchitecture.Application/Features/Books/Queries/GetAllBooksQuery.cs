using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Enums;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public record GetAllBooksQuery(
    string? AuthorFilter,
    Genre? GenreFilter,
    ReadingStatus? StatusFilter,
    int Page = 1,
    int PageSize = 20) : IRequest<PagedResult<BookDto>>;