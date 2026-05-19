using CleanArchitecture.Application.Features.Books.Commands;
using CleanArchitecture.Application.Features.Books.Queries;
using CleanArchitecture.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllBooksQuery query, CancellationToken cancellationToken)
    {
        var book = await mediator.Send(query, cancellationToken);
        return Ok(book);
    }
    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var book = await mediator.Send(new GetBookByIdQuery(id), cancellationToken);
        return Ok(book);
    }
    
    [HttpGet("{id}/details")]
    public async Task<IActionResult> GetByIdWithDetails(int id, CancellationToken cancellationToken)
    {
        var book = await mediator.Send(new GetReadingRecordQuery(id), cancellationToken);
        return Ok(book);
    }
    
    [HttpGet("author/{authorName}")]
    public async Task<IActionResult> GetByAuthorName([FromRoute] string authorName, CancellationToken cancellationToken)
    {
        var book = await mediator.Send(new GetBooksByAuthorQuery(authorName), cancellationToken);
        return Ok(book);
    }
    
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByAuthorName([FromRoute] ReadingStatus status, CancellationToken cancellationToken)
    {
        var book = await mediator.Send(new GetBooksByStatusQuery(status), cancellationToken);
        return Ok(book);
    }
    
    [HttpGet("statistics")]
    public async Task<IActionResult> GetLibraryStatistics(CancellationToken cancellationToken)
    {
        var book = await mediator.Send(new GetLibraryStatsQuery(), cancellationToken);
        return Ok(book);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookCommand command, CancellationToken cancellationToken)
    {
        var bookId = await mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = bookId }, new { id = bookId });
    }

    [HttpPut]
    public async Task<IActionResult> Update(UpdateBookCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteBookCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPut("{id}/start")]
    public async Task<IActionResult> StartReading(int id, CancellationToken cancellationToken)
    {
        await mediator.Send(new StartReadingCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPut("finish")]
    public async Task<IActionResult> FinishReading(FinishReadingCommand command, CancellationToken cancellationToken)
    {
        await mediator.Send(command, cancellationToken);
        return NoContent();
    }
}
