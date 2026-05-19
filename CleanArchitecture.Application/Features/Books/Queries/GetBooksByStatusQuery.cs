using CleanArchitecture.Application.Common.Models;
using CleanArchitecture.Domain.Enums;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public record GetBooksByStatusQuery(ReadingStatus Status) : IRequest<IReadOnlyList<BookDto>>;