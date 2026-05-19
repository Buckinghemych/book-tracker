using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public class GetBooksByAuthorQueryHandler(IBookRepository repository)
    : IRequestHandler<GetBooksByAuthorQuery, IReadOnlyList<BookDto>>
{
    public async Task<IReadOnlyList<BookDto>> Handle(GetBooksByAuthorQuery query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query.Author))
            throw new BadRequestException("Author name cannot be empty.");

        var books = await repository.GetByAuthorAsync(query.Author, cancellationToken);

        return books.Select(BookDto.FromEntity).ToList();
    }
}