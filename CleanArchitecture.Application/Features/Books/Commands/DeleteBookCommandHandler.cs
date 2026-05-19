using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public class DeleteBookCommandHandler(IBookRepository repository) : IRequestHandler<DeleteBookCommand>
{
    public async Task Handle(DeleteBookCommand command, CancellationToken cancellationToken)
    {
        var book = await repository.GetByIdAsync(command.Id, cancellationToken)
                   ?? throw new NotFoundException(nameof(Book), command.Id);

        repository.Remove(book);
        await repository.SaveChangesAsync(cancellationToken);
    }
}