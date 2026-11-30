using FluentValidation;

namespace StayNest.Application.Listings.Commands.CancelReservation;

internal sealed class CancelReservationCommandValidator 
    : AbstractValidator<CancelReservationCommand>
{
    public CancelReservationCommandValidator()
    {
        RuleFor(c => c.ReservationId)
            .NotEmpty();
    }
}
