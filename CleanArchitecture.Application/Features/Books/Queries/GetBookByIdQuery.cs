using CleanArchitecture.Application.Common.Models;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Queries;

public record GetBookByIdQuery(int Id) : IRequest<BookDetailDto>;