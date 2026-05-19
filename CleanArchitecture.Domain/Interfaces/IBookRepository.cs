using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Enums;

namespace CleanArchitecture.Domain.Interfaces;

public interface IBookRepository : IRepository<Book>
{
    Task<Book?> GetByIdWithRecordAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Book>> GetAllWithRecordForStatisticsAsync(CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Book> Books, int TotalCount)> GetAllAsync(
        string? authorFilter,
        Genre? genreFilter,
        ReadingStatus? statusFilter,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Book>> GetByAuthorAsync(string author, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Book>> GetByStatusAsync(ReadingStatus status, CancellationToken cancellationToken = default);
}