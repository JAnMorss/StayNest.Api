using FluentValidation;

namespace StayNest.Application.Listings.Commands.Reserve;

internal sealed class ReserveCommandValidator 
    : AbstractValidator<ReserveCommand>
{
    public ReserveCommandValidator()
    {
        RuleFor(c => c.ListingId)
            .NotEmpty();

        RuleFor(c => c.StartDate)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Reservation start date must be in the future.");

        RuleFor(c => c.EndDate)
            .NotEmpty()
            .GreaterThan(c => c.StartDate)
            .WithMessage("Reservation end date must be after the start date.");
    }
}