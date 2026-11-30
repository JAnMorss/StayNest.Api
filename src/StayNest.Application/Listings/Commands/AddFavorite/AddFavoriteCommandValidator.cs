using FluentValidation;

namespace StayNest.Application.Listings.Commands.AddFavorite;

internal sealed class AddFavoriteCommandValidator 
    : AbstractValidator<AddFavoriteCommand>
{
    public AddFavoriteCommandValidator()
    {
        RuleFor(c => c.ListingId)
            .NotEmpty();
    }
}