using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Enums;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public class GetLibraryStatsQueryHandler(IBookRepository repository)
    : IRequestHandler<GetLibraryStatsQuery, LibraryStatsDto>
{
    public async Task<LibraryStatsDto> Handle(GetLibraryStatsQuery query, CancellationToken cancellationToken)
    {
        var allBooks = await repository.GetAllWithRecordForStatisticsAsync(cancellationToken);
        var allBooksList = allBooks.ToList();

        var statusCounts = allBooksList
            .GroupBy(b => b.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToList();

        var unread = statusCounts.FirstOrDefault(s => s.Status == ReadingStatus.Unread)?.Count ?? 0;
        var currentlyReading = statusCounts.FirstOrDefault(s => s.Status == ReadingStatus.Reading)?.Count ?? 0;
        var finished = statusCounts.FirstOrDefault(s => s.Status == ReadingStatus.Finished)?.Count ?? 0;

        var averageRating = allBooksList.Where(i => i.ReadingRecord != null)
            .Select(i => i.ReadingRecord)
            .Average(i => i!.Rating);

        var favouriteGenre = allBooksList
            .Where(b => b.Status == ReadingStatus.Finished)
            .GroupBy(b => b.Genre)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key.ToString())
            .FirstOrDefault();

        return new LibraryStatsDto(
            TotalBooks: allBooksList.Count,
            UnreadBooks: unread,
            CurrentlyReading: currentlyReading,
            FinishedBooks: finished,
            AverageRating: Math.Round(averageRating, 2),
            FavouriteGenre: favouriteGenre);
    }
}