using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Enums;

namespace CleanArchitecture.Application.Common.Models;

public record BookDto(
    int Id,
    string Title,
    string? Author,
    int? PublishedYear,
    Genre Genre,
    ReadingStatus Status)
{
    public static BookDto FromEntity(Book book) => new(
        book.Id,
        book.Title,
        book.Author,
        book.PublishedYear,
        book.Genre,
        book.Status);
}