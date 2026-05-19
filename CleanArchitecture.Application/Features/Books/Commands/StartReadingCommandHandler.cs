using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public class StartReadingCommandHandler(IBookRepository repository) : IRequestHandler<StartReadingCommand>
{
    public async Task Handle(StartReadingCommand command, CancellationToken cancellationToken)
    {
        var book = await repository.GetByIdAsync(command.BookId, cancellationToken)
                   ?? throw new NotFoundException(nameof(Book), command.BookId);

        book.StartReading();

        repository.Update(book);
        await repository.SaveChangesAsync(cancellationToken);
    }
}