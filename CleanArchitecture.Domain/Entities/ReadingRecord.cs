using CleanArchitecture.Domain.Common;

namespace CleanArchitecture.Domain.Entities;

public class ReadingRecord : BaseEntity
{
    public int BookId { get; set; }
    public int Rating { get; set; }
    public string? Notes { get; set; }
    public DateTime FinishedAtUtc { get; set; }

    public Book Book { get; set; }

    public static ReadingRecord Create(int bookId, int rating, string? notes)
    {
        if (rating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be 1–5");

        var readingRecord = new ReadingRecord
        {
            BookId = bookId,
            Rating = rating,
            Notes = notes,
            FinishedAtUtc = DateTime.UtcNow,
            RecordCreatedAtUtc = DateTime.UtcNow,
            RecordUpdatedAtUtc = DateTime.UtcNow,
        };
        
        return readingRecord;
    }
}