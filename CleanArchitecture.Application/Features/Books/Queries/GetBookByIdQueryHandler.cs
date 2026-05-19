using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public class GetBookByIdQueryHandler(IBookRepository repository) : IRequestHandler<GetBookByIdQuery, BookDetailDto>
{
    public async Task<BookDetailDto> Handle(GetBookByIdQuery query, CancellationToken cancellationToken)
    {
        var book = await repository.GetByIdWithRecordAsync(query.Id, cancellationToken)
                   ?? throw new NotFoundException(nameof(Book), query.Id);

        return BookDetailDto.FromEntity(book);
    }
}