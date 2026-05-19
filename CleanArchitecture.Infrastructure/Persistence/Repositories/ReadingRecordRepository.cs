using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interfaces;

namespace CleanArchitecture.Infrastructure.Persistence.Repositories;

public class ReadingRecordRepository(ApplicationDbContext context) : BaseRepository<ReadingRecord>(context), IReadingRecordRepository
{
}