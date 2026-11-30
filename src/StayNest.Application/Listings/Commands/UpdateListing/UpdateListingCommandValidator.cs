using FluentValidation;

namespace StayNest.Application.Listings.Commands.UpdateListing;

internal sealed class UpdateListingCommandValidator 
    : AbstractValidator<UpdateListingCommand>
{
    public UpdateListingCommandValidator()
    {
        RuleFor(c => c.Id)
            .NotEmpty();

        RuleFor(c => c.Title)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(c => c.Description)
            .NotEmpty()
            .MaximumLength(2000);

        RuleFor(c => c.Category)
            .NotEmpty();

        RuleFor(c => c.RoomCount)
            .GreaterThan(0);

        RuleFor(c => c.BathroomCount)
            .GreaterThan(0);

        RuleFor(c => c.GuestCount)
            .GreaterThan(0);

        RuleFor(c => c.LocationValue)
            .NotEmpty();

        RuleFor(c => c.Price)
            .GreaterThan(0);
    }
}