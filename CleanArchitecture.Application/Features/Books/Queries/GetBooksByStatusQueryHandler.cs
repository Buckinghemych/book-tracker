using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public class GetBooksByStatusQueryHandler(IBookRepository repository)
    : IRequestHandler<GetBooksByStatusQuery, IReadOnlyList<BookDto>>
{
    public async Task<IReadOnlyList<BookDto>> Handle(GetBooksByStatusQuery query, CancellationToken cancellationToken)
    {
        var books = await repository.GetByStatusAsync(query.Status, cancellationToken);

        return books.Select(BookDto.FromEntity).ToList();
    }
}