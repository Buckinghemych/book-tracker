using CleanArchitecture.Domain.Common;
using CleanArchitecture.Domain.Enums;
using CleanArchitecture.Domain.Exceptions;

namespace CleanArchitecture.Domain.Entities;

public class Book : BaseEntity
{
    public required string Title { get; set; }
    public string? Author { get; set; }
    public int? PublishedYear { get; set; }
    public Genre Genre { get; set; }
    public ReadingStatus Status { get; set; }

    public ReadingRecord? ReadingRecord { get; set; }

    public static Book Create(string title, string? author, int? publishedYear, Genre genre)
    {
        var book = new Book
        {
            Title = title,
            Author = author,
            PublishedYear = publishedYear,
            Genre = genre,
            Status = ReadingStatus.Unread,
            RecordCreatedAtUtc = DateTime.UtcNow,
            RecordUpdatedAtUtc = DateTime.UtcNow,
        };
        
        return book;
    }
    
    public void Update(string title, string? author, int? publishedYear, Genre genre)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new BadRequestException("Title cannot be empty.");

        Title = title;
        Author = author;
        PublishedYear = publishedYear;
        Genre = genre;
    }

    public void StartReading()
    {
        if (Status != ReadingStatus.Unread)
            throw new BadRequestException("Only books with 'Unread' status can be started.");

        Status = ReadingStatus.Reading;
    }
    
    public void FinishReading(int rating, string? notes)
    {
        Status = ReadingStatus.Finished;
        ReadingRecord = ReadingRecord.Create(Id, rating, notes);
    }
}