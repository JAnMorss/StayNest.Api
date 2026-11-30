using FluentValidation;

namespace StayNest.Application.Listings.Commands.DeleteListing;

internal sealed class DeleteListingCommandValidator 
    : AbstractValidator<DeleteListingCommand>
{
    public DeleteListingCommandValidator()
    {
        RuleFor(c => c.ListingId)
            .NotEmpty();
    }
}