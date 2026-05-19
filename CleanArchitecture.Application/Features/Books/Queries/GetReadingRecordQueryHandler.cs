using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public class GetReadingRecordQueryHandler(IBookRepository repository)
    : IRequestHandler<GetReadingRecordQuery, ReadingRecordDto>
{
    public async Task<ReadingRecordDto> Handle(GetReadingRecordQuery query, CancellationToken cancellationToken)
    {
        var book = await repository.GetByIdWithRecordAsync(query.BookId, cancellationToken)
                   ?? throw new NotFoundException(nameof(Book), query.BookId);

        if (book.ReadingRecord is null)
            throw new NotFoundException(nameof(ReadingRecord), query.BookId);

        return ReadingRecordDto.FromEntity(book.ReadingRecord);
    }
}