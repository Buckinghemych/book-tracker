using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Common.Models;

public record ReadingRecordDto(
    int Id,
    int BookId,
    int Rating,
    string? Notes,
    DateTime FinishedAtUtc)
{
    public static ReadingRecordDto FromEntity(ReadingRecord record) => new(
        record.Id,
        record.BookId,
        record.Rating,
        record.Notes,
        record.FinishedAtUtc);
}