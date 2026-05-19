using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public class GetAllBooksQueryHandler(IBookRepository repository)
    : IRequestHandler<GetAllBooksQuery, PagedResult<BookDto>>
{
    public async Task<PagedResult<BookDto>> Handle(GetAllBooksQuery query, CancellationToken cancellationToken)
    {
        var (books, totalCount) = await repository.GetAllAsync(
            authorFilter: query.AuthorFilter,
            genreFilter: query.GenreFilter,
            statusFilter: query.StatusFilter,
            page: query.Page,
            pageSize: query.PageSize,
            cancellationToken: cancellationToken);

        var items = books.Select(BookDto.FromEntity).ToList();

        return new PagedResult<BookDto>(items, totalCount, query.Page, query.PageSize);
    }
}