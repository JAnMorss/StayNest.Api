using FluentValidation;

namespace StayNest.Application.Listings.Commands.RemoveFavorite;

internal sealed class RemoveFavoriteCommandValidator 
    : AbstractValidator<RemoveFavoriteCommand>
{
    public RemoveFavoriteCommandValidator()
    {
        RuleFor(c => c.ListingId)
            .NotEmpty();
    }
}