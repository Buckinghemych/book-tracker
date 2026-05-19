using FluentValidation;

namespace CleanArchitecture.Application.Features.Books.Queries;

public class GetAllBooksQueryValidator : AbstractValidator<GetAllBooksQuery>
{
    public GetAllBooksQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThanOrEqualTo(1).WithMessage("Page must be at least 1.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("Page size must be between 1 and 100.");

        RuleFor(x => x.GenreFilter)
            .IsInEnum().WithMessage("Invalid genre value.")
            .When(x => x.GenreFilter.HasValue);

        RuleFor(x => x.StatusFilter)
            .IsInEnum().WithMessage("Invalid status value.")
            .When(x => x.StatusFilter.HasValue);
    }
}