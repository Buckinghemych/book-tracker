using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Enums;

namespace CleanArchitecture.Application.Common.Models;

public record BookDetailDto(
    int Id,
    string Title,
    string? Author,
    int? PublishedYear,
    string Genre,
    ReadingStatus Status,
    DateTime RecordCreatedAtUtc,
    ReadingRecordDto? ReadingRecord)
{
    public static BookDetailDto FromEntity(Book book) => new(
        book.Id,
        book.Title,
        book.Author,
        book.PublishedYear,
        book.Genre.ToString(),
        book.Status,
        book.RecordCreatedAtUtc,
        book.ReadingRecord is not null
            ? ReadingRecordDto.FromEntity(book.ReadingRecord)
            : null);
}