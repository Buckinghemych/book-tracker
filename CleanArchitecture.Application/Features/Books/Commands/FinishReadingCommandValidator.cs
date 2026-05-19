using FluentValidation;

namespace CleanArchitecture.Application.Features.Books.Commands;

public class FinishReadingCommandValidator : AbstractValidator<FinishReadingCommand>
{
    public FinishReadingCommandValidator()
    {
        RuleFor(x => x.BookId)
            .NotEmpty().WithMessage("BookId is required.");

        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");

        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes must not exceed 2000 characters.")
            .When(x => x.Notes is not null);
    }
}