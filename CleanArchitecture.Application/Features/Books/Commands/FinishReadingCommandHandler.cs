using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Exceptions;
using CleanArchitecture.Domain.Interfaces;
using MediatR;

namespace CleanArchitecture.Application.Features.Books.Commands;

public class FinishReadingCommandHandler(IBookRepository repository) : IRequestHandler<FinishReadingCommand>
{
    public async Task Handle(FinishReadingCommand command, CancellationToken cancellationToken)
    {
        var book = await repository.GetByIdAsync(command.BookId, cancellationToken)
                   ?? throw new NotFoundException(nameof(Book), command.BookId);

        book.FinishReading(command.Rating, command.Notes);

        repository.Update(book);
        await repository.SaveChangesAsync(cancellationToken);
    }
}