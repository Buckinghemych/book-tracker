using CleanArchitecture.Application.Common.Models;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public record GetLibraryStatsQuery : IRequest<LibraryStatsDto>;