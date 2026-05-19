using CleanArchitecture.Application.Common.Models;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public record GetReadingRecordQuery(int BookId) : IRequest<ReadingRecordDto>;