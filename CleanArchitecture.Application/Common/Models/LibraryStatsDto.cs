namespace CleanArchitecture.Application.Common.Models;

public record LibraryStatsDto(
    int TotalBooks,
    int UnreadBooks,
    int CurrentlyReading,
    int FinishedBooks,
    double AverageRating,
    string? FavouriteGenre);