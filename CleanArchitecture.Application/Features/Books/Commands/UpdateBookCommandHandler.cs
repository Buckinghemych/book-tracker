using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public class UpdateBookCommandHandler(IBookRepository bookRepository)
    : IRequestHandler<UpdateBookCommand>
{
    public async Task Handle(UpdateBookCommand request, CancellationToken cancellationToken)
    {
        var repository = await bookRepository.GetByIdAsync(request.Id, cancellationToken);
        var book = Book.Create(request.Title, request.Author, request.PublishedYear, request.Genre);

        bookRepository.Update(book);
        await bookRepository.SaveChangesAsync(cancellationToken);
    }
}