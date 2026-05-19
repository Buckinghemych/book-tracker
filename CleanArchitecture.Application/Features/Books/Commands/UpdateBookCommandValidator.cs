using FluentValidation;

namespace CleanArchitecture.Application.Features.Books.Commands;

public class UpdateBookCommandValidator : AbstractValidator<UpdateBookCommand>
{
    public UpdateBookCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(300).WithMessage("Title must not exceed 300 characters.");

        RuleFor(x => x.Author)
            .MaximumLength(200).WithMessage("Author must not exceed 200 characters.")
            .When(i => i.Author is not null);

        RuleFor(x => x.PublishedYear)
            .InclusiveBetween(1000, 9999).WithMessage("Published year must be between 1000 and 9999.")
            .When(i => i.PublishedYear is not null);

        RuleFor(x => x.Genre)
            .IsInEnum().WithMessage("Invalid genre value.");
    }
}