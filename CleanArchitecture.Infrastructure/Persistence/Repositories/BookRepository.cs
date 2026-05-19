using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Enums;
using CleanArchitecture.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Persistence.Repositories;

public class BookRepository(ApplicationDbContext context) : BaseRepository<Book>(context), IBookRepository
{
    public async Task<Book?> GetByIdWithRecordAsync(int id, CancellationToken cancellationToken = default)
    {
        return await context.Books
            .Include(b => b.ReadingRecord)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
    }
    
    public async Task<IReadOnlyList<Book>> GetAllWithRecordForStatisticsAsync(CancellationToken cancellationToken = default)
    {
        return await context.Books
            .AsNoTracking()
            .Include(b => b.ReadingRecord)
            .ToListAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Book> Books, int TotalCount)> GetAllAsync(
        string? authorFilter,
        Genre? genreFilter,
        ReadingStatus? statusFilter,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(authorFilter))
            query = query.Where(b => !string.IsNullOrEmpty(b.Author) && b.Author.Contains(authorFilter));

        if (genreFilter.HasValue)
            query = query.Where(b => b.Genre == genreFilter.Value);

        if (statusFilter.HasValue)
            query = query.Where(b => b.Status == statusFilter.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var books = await query
            .OrderBy(b => b.Title)
            .ThenBy(b => b.Author)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (books, totalCount);
    }

    public async Task<IReadOnlyList<Book>> GetByAuthorAsync(string author, CancellationToken cancellationToken = default)
    {
        return await context.Books
            .Where(b => !string.IsNullOrEmpty(b.Author) && b.Author.Contains(author))
            .OrderBy(b => b.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Book>> GetByStatusAsync(ReadingStatus status, CancellationToken cancellationToken = default)
    {
        return await context.Books
            .Where(b => b.Status == status)
            .OrderBy(b => b.Title)
            .ThenBy(b => b.Author)
            .ToListAsync(cancellationToken);
    }
}